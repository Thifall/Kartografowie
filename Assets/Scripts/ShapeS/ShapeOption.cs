using System;
using UnityEngine;

namespace Kartografowie.Shapes
{
    [Serializable]
    public sealed class ShapeOption
    {
        [SerializeField, HideInInspector] private string optionId;
        [SerializeField] private ShapeDefinition definition;
        [SerializeField] private bool grantsCoin;

        public string OptionId => optionId;
        public ShapeDefinition Definition => definition;
        public bool GrantsCoin => grantsCoin;

        public ShapeOption(ShapeDefinition definition, bool grantsCoin = false)
        {
            optionId = Guid.NewGuid().ToString("N");
            this.definition = definition;
            this.grantsCoin = grantsCoin;
        }

#if UNITY_EDITOR
        internal void ResetId() => optionId = Guid.NewGuid().ToString("N");
#endif
    }
}
