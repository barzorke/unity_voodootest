using UnityEngine;
using System;
using System.Collections;


//==================================================================================//
[AttributeUsage( AttributeTargets.Field | AttributeTargets.Property |
    AttributeTargets.Class | AttributeTargets.Struct, Inherited = true )]
public class ConditionalShowAttribute : PropertyAttribute
{
    //The name of the bool field that will be in control
    public string[] ConditionalSourceField { get; private set; } = new string[0];
    public bool ConditionOfField { get; private set; } = true;
    public string[] ValueSourceField { get; private set; } = null;

    //TRUE = Hide in inspector / FALSE = Disable in inspector 
    public bool HideInInspector { get; private set; } = false;


    //==================================================================================//
    public ConditionalShowAttribute( string conditionalSourceField, bool conditionsOfField = true, bool hideInInspector = true)
    {
        this.Initialization( conditionalSourceField, conditionsOfField, hideInInspector );
    }

    //==================================================================================//
    public ConditionalShowAttribute( string conditionalSourceField, string valueOfField, bool conditionsOfField = true, bool hideInInspector = true)
    {
        this.InitializationWithValueOfField( conditionalSourceField, valueOfField, conditionsOfField, hideInInspector );
    }


    //==================================================================================//
    private void Initialization( string conditionalSourceField, bool conditionsOfField, bool hideInInspector )
    {
        if ( conditionalSourceField.Contains( "," ) )
        {
            this.ConditionalSourceField     = conditionalSourceField.Split( ',' );
        }
        else
        {
            this.ConditionalSourceField     = new string[1];
            this.ConditionalSourceField[0]  = conditionalSourceField;
        }

        this.ConditionOfField   = conditionsOfField;
        this.HideInInspector    = hideInInspector;
    }


    //==================================================================================//
    private void InitializationWithValueOfField( string conditionalSourceField, string valueOfField, bool conditionsOfField, bool hideInInspector )
    {
        this.Initialization( conditionalSourceField, conditionsOfField, hideInInspector );

        if( valueOfField.Contains( "," ) )
        {
            this.ValueSourceField           = valueOfField.Split( ',' );
        }
        else
        {
            this.ValueSourceField           = new string[] { valueOfField };
        }
    }
}
