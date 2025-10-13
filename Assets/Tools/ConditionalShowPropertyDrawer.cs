#if UNITY_EDITOR

using UnityEngine;
using UnityEditor;

//==================================================================================//
[CustomPropertyDrawer( typeof( ConditionalShowAttribute ) )]
public class ConditionalHidePropertyDrawer : PropertyDrawer
{
#if UNITY_EDITOR

    //==================================================================================//
    public override void OnGUI( Rect position, SerializedProperty property, GUIContent label )
    {
        ConditionalShowAttribute condHAtt = (ConditionalShowAttribute)attribute;
        bool enabled = GetConditionalHideAttributeResult( condHAtt, property );

        bool wasEnabled = GUI.enabled;
        GUI.enabled = enabled;
        if ( !condHAtt.HideInInspector || enabled )
        {
            EditorGUI.PropertyField( position, property, label, true );
        }

        GUI.enabled = wasEnabled;
    }
#endif

    //==================================================================================//
    public override float GetPropertyHeight( SerializedProperty property, GUIContent label )
    {
        ConditionalShowAttribute condHAtt = (ConditionalShowAttribute)attribute;
        bool enabled = GetConditionalHideAttributeResult( condHAtt, property );

        if ( !condHAtt.HideInInspector || enabled )
        {
            return EditorGUI.GetPropertyHeight( property, label );
        }
        else
        {
            return -EditorGUIUtility.standardVerticalSpacing;
        }
    }

    //==================================================================================//
    private bool GetConditionalHideAttributeResult( ConditionalShowAttribute condHAtt, SerializedProperty property )
    {
        bool enabled = true;

        for ( int i=0; i<condHAtt.ConditionalSourceField.Length; i++ )
        {
            SerializedProperty sourcePropertyValue = property.serializedObject.FindProperty( condHAtt.ConditionalSourceField[i] );
            if( sourcePropertyValue != null && enabled == true )
            {
                if( condHAtt.ValueSourceField != null )
                {
                    switch ( sourcePropertyValue.propertyType )
                    {
                        case SerializedPropertyType.Enum:
                            string str = sourcePropertyValue.enumNames[sourcePropertyValue.enumValueIndex];
                            if(condHAtt.ConditionalSourceField.Length == 1 && condHAtt.ValueSourceField.Length > 1 )
                            {
                                enabled     = false;
                                for( int j=0; j<condHAtt.ValueSourceField.Length; j++)
                                {
                                    enabled = enabled || ( str == condHAtt.ValueSourceField[j]);
                                }
                            }
                            else
                            {
                                enabled = ( str == condHAtt.ValueSourceField[i] );
                            }
                            break;
                        case SerializedPropertyType.Integer:
                            enabled = (sourcePropertyValue.intValue == int.Parse( condHAtt.ValueSourceField[i]) );
                            break;
                        case SerializedPropertyType.String:
                            enabled = (sourcePropertyValue.stringValue == condHAtt.ValueSourceField[i] );
                            break;
                        case SerializedPropertyType.Float:
                            enabled = (sourcePropertyValue.floatValue == float.Parse( condHAtt.ValueSourceField[i] ));
                            break;
                        case SerializedPropertyType.Boolean:
                            enabled = (sourcePropertyValue.boolValue == bool.Parse(condHAtt.ValueSourceField[i]));
                            break;
                    }

                    enabled = (enabled == condHAtt.ConditionOfField);
                }
                else
                {
                    enabled = (sourcePropertyValue.boolValue == condHAtt.ConditionOfField);
                }
            }
        }

        return enabled;
    }
}
#endif
