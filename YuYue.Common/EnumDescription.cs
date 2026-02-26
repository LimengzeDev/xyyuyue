using System;
using System.Collections;
using System.Reflection;

namespace YuYue.Common
{
	// Token: 0x0200000D RID: 13
	[AttributeUsage(AttributeTargets.Enum | AttributeTargets.Field)]
	public class EnumDescription : Attribute
	{
		// Token: 0x06000084 RID: 132 RVA: 0x00004D0F File Offset: 0x00002F0F
		public EnumDescription(string enumDisplayText) : this(enumDisplayText, 5)
		{
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00004D19 File Offset: 0x00002F19
		public EnumDescription(string enumDisplayText, int enumRank)
		{
			this.enumDisplayText = enumDisplayText;
			this.enumRank = enumRank;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00004D30 File Offset: 0x00002F30
		public static string GetEnumText(Type enumType)
		{
			EnumDescription[] customAttributes = (EnumDescription[])enumType.GetCustomAttributes(typeof(EnumDescription), false);
			if (customAttributes.Length != 1)
			{
				return string.Empty;
			}
			return customAttributes[0].EnumDisplayText;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00004D68 File Offset: 0x00002F68
		public static string GetFieldText(object enumValue)
		{
			foreach (EnumDescription description in EnumDescription.GetFieldTexts(enumValue.GetType(), EnumDescription.SortType.Default))
			{
				if (description.fieldIno.Name == enumValue.ToString())
				{
					return description.EnumDisplayText;
				}
			}
			return string.Empty;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00004DB8 File Offset: 0x00002FB8
		public static string GetDescription(Enum value)
		{
			if (value == null)
			{
				throw new ArgumentException("value");
			}
			string description = value.ToString();
			EnumDescription[] attributes = (EnumDescription[])value.GetType().GetField(description).GetCustomAttributes(typeof(EnumDescription), false);
			if (attributes != null && attributes.Length != 0)
			{
				description = attributes[0].EnumDisplayText;
			}
			return description;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00004E0D File Offset: 0x0000300D
		public static EnumDescription[] GetFieldTexts(Type enumType)
		{
			return EnumDescription.GetFieldTexts(enumType, EnumDescription.SortType.Default);
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00004E18 File Offset: 0x00003018
		public static EnumDescription[] GetFieldTexts(Type enumType, EnumDescription.SortType sortType)
		{
			if (!EnumDescription.cachedEnum.Contains(enumType.FullName))
			{
				FieldInfo[] fields = enumType.GetFields();
				ArrayList list = new ArrayList();
				foreach (FieldInfo info in fields)
				{
					object[] customAttributes = info.GetCustomAttributes(typeof(EnumDescription), false);
					if (customAttributes.Length == 1)
					{
						((EnumDescription)customAttributes[0]).fieldIno = info;
						list.Add(customAttributes[0]);
					}
				}
				EnumDescription.cachedEnum.Add(enumType.FullName, (EnumDescription[])list.ToArray(typeof(EnumDescription)));
			}
			EnumDescription[] descriptionArray = (EnumDescription[])EnumDescription.cachedEnum[enumType.FullName];
			if (descriptionArray.Length == 0)
			{
				throw new NotSupportedException("枚举类型[" + enumType.Name + "]未定义属性EnumValueDescription");
			}
			for (int i = 0; i < descriptionArray.Length; i++)
			{
				if (sortType == EnumDescription.SortType.Default)
				{
					return descriptionArray;
				}
				for (int j = i; j < descriptionArray.Length; j++)
				{
					bool flag = false;
					if (sortType != EnumDescription.SortType.DisplayText)
					{
						if (sortType == EnumDescription.SortType.Rank)
						{
							if (descriptionArray[i].EnumRank > descriptionArray[j].EnumRank)
							{
								flag = true;
							}
						}
					}
					else if (string.Compare(descriptionArray[i].EnumDisplayText, descriptionArray[j].EnumDisplayText) > 0)
					{
						flag = true;
					}
					if (flag)
					{
						EnumDescription description = descriptionArray[i];
						descriptionArray[i] = descriptionArray[j];
						descriptionArray[j] = description;
					}
				}
			}
			return descriptionArray;
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00004F6F File Offset: 0x0000316F
		public string EnumDisplayText
		{
			get
			{
				return this.enumDisplayText;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00004F77 File Offset: 0x00003177
		public int EnumRank
		{
			get
			{
				return this.enumRank;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00004F7F File Offset: 0x0000317F
		public int EnumValue
		{
			get
			{
				return (int)this.fieldIno.GetValue(null);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00004F92 File Offset: 0x00003192
		public string FieldName
		{
			get
			{
				return this.fieldIno.Name;
			}
		}

		// Token: 0x04000013 RID: 19
		private static Hashtable cachedEnum = new Hashtable();

		// Token: 0x04000014 RID: 20
		private string enumDisplayText;

		// Token: 0x04000015 RID: 21
		private int enumRank;

		// Token: 0x04000016 RID: 22
		private FieldInfo fieldIno;

		// Token: 0x02000035 RID: 53
		public enum SortType
		{
			// Token: 0x040000A4 RID: 164
			Default,
			// Token: 0x040000A5 RID: 165
			DisplayText,
			// Token: 0x040000A6 RID: 166
			Rank
		}
	}
}
