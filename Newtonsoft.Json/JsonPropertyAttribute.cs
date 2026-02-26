using System;

namespace Newtonsoft.Json
{
	// Token: 0x0200001F RID: 31
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
	public sealed class JsonPropertyAttribute : Attribute
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00003352 File Offset: 0x00001552
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x0000335A File Offset: 0x0000155A
		public Type ItemConverterType { get; set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00003363 File Offset: 0x00001563
		// (set) Token: 0x060000AA RID: 170 RVA: 0x0000336B File Offset: 0x0000156B
		public object[] ItemConverterParameters { get; set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00003374 File Offset: 0x00001574
		// (set) Token: 0x060000AC RID: 172 RVA: 0x0000337C File Offset: 0x0000157C
		public Type NamingStrategyType { get; set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00003385 File Offset: 0x00001585
		// (set) Token: 0x060000AE RID: 174 RVA: 0x0000338D File Offset: 0x0000158D
		public object[] NamingStrategyParameters { get; set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00003398 File Offset: 0x00001598
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x000033BE File Offset: 0x000015BE
		public NullValueHandling NullValueHandling
		{
			get
			{
				NullValueHandling? nullValueHandling = this._nullValueHandling;
				if (nullValueHandling == null)
				{
					return NullValueHandling.Include;
				}
				return nullValueHandling.GetValueOrDefault();
			}
			set
			{
				this._nullValueHandling = new NullValueHandling?(value);
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x000033CC File Offset: 0x000015CC
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x000033F2 File Offset: 0x000015F2
		public DefaultValueHandling DefaultValueHandling
		{
			get
			{
				DefaultValueHandling? defaultValueHandling = this._defaultValueHandling;
				if (defaultValueHandling == null)
				{
					return DefaultValueHandling.Include;
				}
				return defaultValueHandling.GetValueOrDefault();
			}
			set
			{
				this._defaultValueHandling = new DefaultValueHandling?(value);
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00003400 File Offset: 0x00001600
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x00003426 File Offset: 0x00001626
		public ReferenceLoopHandling ReferenceLoopHandling
		{
			get
			{
				ReferenceLoopHandling? referenceLoopHandling = this._referenceLoopHandling;
				if (referenceLoopHandling == null)
				{
					return ReferenceLoopHandling.Error;
				}
				return referenceLoopHandling.GetValueOrDefault();
			}
			set
			{
				this._referenceLoopHandling = new ReferenceLoopHandling?(value);
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00003434 File Offset: 0x00001634
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x0000345A File Offset: 0x0000165A
		public ObjectCreationHandling ObjectCreationHandling
		{
			get
			{
				ObjectCreationHandling? objectCreationHandling = this._objectCreationHandling;
				if (objectCreationHandling == null)
				{
					return ObjectCreationHandling.Auto;
				}
				return objectCreationHandling.GetValueOrDefault();
			}
			set
			{
				this._objectCreationHandling = new ObjectCreationHandling?(value);
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00003468 File Offset: 0x00001668
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x0000348E File Offset: 0x0000168E
		public TypeNameHandling TypeNameHandling
		{
			get
			{
				TypeNameHandling? typeNameHandling = this._typeNameHandling;
				if (typeNameHandling == null)
				{
					return TypeNameHandling.None;
				}
				return typeNameHandling.GetValueOrDefault();
			}
			set
			{
				this._typeNameHandling = new TypeNameHandling?(value);
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x0000349C File Offset: 0x0000169C
		// (set) Token: 0x060000BA RID: 186 RVA: 0x000034C2 File Offset: 0x000016C2
		public bool IsReference
		{
			get
			{
				return this._isReference ?? false;
			}
			set
			{
				this._isReference = new bool?(value);
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000BB RID: 187 RVA: 0x000034D0 File Offset: 0x000016D0
		// (set) Token: 0x060000BC RID: 188 RVA: 0x000034F6 File Offset: 0x000016F6
		public int Order
		{
			get
			{
				int? order = this._order;
				if (order == null)
				{
					return 0;
				}
				return order.GetValueOrDefault();
			}
			set
			{
				this._order = new int?(value);
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00003504 File Offset: 0x00001704
		// (set) Token: 0x060000BE RID: 190 RVA: 0x0000352A File Offset: 0x0000172A
		public Required Required
		{
			get
			{
				Required? required = this._required;
				if (required == null)
				{
					return Required.Default;
				}
				return required.GetValueOrDefault();
			}
			set
			{
				this._required = new Required?(value);
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00003538 File Offset: 0x00001738
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00003540 File Offset: 0x00001740
		public string PropertyName { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x0000354C File Offset: 0x0000174C
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00003572 File Offset: 0x00001772
		public ReferenceLoopHandling ItemReferenceLoopHandling
		{
			get
			{
				ReferenceLoopHandling? itemReferenceLoopHandling = this._itemReferenceLoopHandling;
				if (itemReferenceLoopHandling == null)
				{
					return ReferenceLoopHandling.Error;
				}
				return itemReferenceLoopHandling.GetValueOrDefault();
			}
			set
			{
				this._itemReferenceLoopHandling = new ReferenceLoopHandling?(value);
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00003580 File Offset: 0x00001780
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x000035A6 File Offset: 0x000017A6
		public TypeNameHandling ItemTypeNameHandling
		{
			get
			{
				TypeNameHandling? itemTypeNameHandling = this._itemTypeNameHandling;
				if (itemTypeNameHandling == null)
				{
					return TypeNameHandling.None;
				}
				return itemTypeNameHandling.GetValueOrDefault();
			}
			set
			{
				this._itemTypeNameHandling = new TypeNameHandling?(value);
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x000035B4 File Offset: 0x000017B4
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x000035DA File Offset: 0x000017DA
		public bool ItemIsReference
		{
			get
			{
				return this._itemIsReference ?? false;
			}
			set
			{
				this._itemIsReference = new bool?(value);
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x000035E8 File Offset: 0x000017E8
		public JsonPropertyAttribute()
		{
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x000035F0 File Offset: 0x000017F0
		public JsonPropertyAttribute(string propertyName)
		{
			this.PropertyName = propertyName;
		}

		// Token: 0x04000049 RID: 73
		internal NullValueHandling? _nullValueHandling;

		// Token: 0x0400004A RID: 74
		internal DefaultValueHandling? _defaultValueHandling;

		// Token: 0x0400004B RID: 75
		internal ReferenceLoopHandling? _referenceLoopHandling;

		// Token: 0x0400004C RID: 76
		internal ObjectCreationHandling? _objectCreationHandling;

		// Token: 0x0400004D RID: 77
		internal TypeNameHandling? _typeNameHandling;

		// Token: 0x0400004E RID: 78
		internal bool? _isReference;

		// Token: 0x0400004F RID: 79
		internal int? _order;

		// Token: 0x04000050 RID: 80
		internal Required? _required;

		// Token: 0x04000051 RID: 81
		internal bool? _itemIsReference;

		// Token: 0x04000052 RID: 82
		internal ReferenceLoopHandling? _itemReferenceLoopHandling;

		// Token: 0x04000053 RID: 83
		internal TypeNameHandling? _itemTypeNameHandling;
	}
}
