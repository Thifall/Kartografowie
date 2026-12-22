using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class AssetIntegrityTests
    {
        [Test]
        public void BuildScenesAndPrefabsHaveValidBindings()
        {
            foreach (var entry in EditorBuildSettings.scenes.Where(s => s.enabled))
            {
                Assert.NotNull(AssetDatabase.LoadAssetAtPath<SceneAsset>(entry.path), entry.path);
                var scene = EditorSceneManager.OpenPreviewScene(entry.path);
                try
                {
                    foreach (var root in scene.GetRootGameObjects()) Check(root, entry.path);
                }
                finally { EditorSceneManager.ClosePreviewScene(scene); }
            }

            foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                Check(AssetDatabase.LoadAssetAtPath<GameObject>(path), path);
            }
        }

        private static void Check(GameObject root, string path)
        {
            foreach (var component in root.GetComponentsInChildren<Component>(true))
            {
                Assert.IsTrue(component, path + " missing script");
                var location = path + " / " + component.name;
                var field = new SerializedObject(component).GetIterator();
                while (field.Next(true))
                {
                    if (field.propertyType == SerializedPropertyType.ObjectReference &&
                        !field.objectReferenceEntityIdValue.Equals(default(EntityId)))
                        Assert.IsTrue(field.objectReferenceValue, location + " " + field.propertyPath);

                    if (field.name != "m_MethodName" || !field.propertyPath.Contains("m_PersistentCalls")) continue;
                    var target = field.serializedObject.FindProperty(
                        field.propertyPath.Replace("m_MethodName", "m_Target")).objectReferenceValue;
                    Assert.IsTrue(target, location);
                    Assert.IsTrue(target.GetType().GetMethods().Any(m => m.Name == field.stringValue),
                        location + " " + field.stringValue);
                }

                if (!(component is Animator animator) || !animator.runtimeAnimatorController) continue;
                foreach (var clip in animator.runtimeAnimatorController.animationClips)
                foreach (var binding in AnimationUtility.GetCurveBindings(clip)
                    .Concat(AnimationUtility.GetObjectReferenceCurveBindings(clip)))
                    Assert.IsTrue(AnimationUtility.GetAnimatedObject(animator.gameObject, binding),
                        location + " " + clip.name + "/" + binding.path);
            }
        }
    }
}
