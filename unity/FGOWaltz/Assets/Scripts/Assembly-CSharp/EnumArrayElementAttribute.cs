using System;
using UnityEngine;

public class EnumArrayElementAttribute : PropertyAttribute
{
	public string[] names;

	public EnumArrayElementAttribute(Type enumType)
	{
	}
}
