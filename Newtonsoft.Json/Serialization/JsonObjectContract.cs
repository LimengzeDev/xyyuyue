using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000089 RID: 137
	public class JsonObjectContract : JsonContainerContract
	{
		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060006E8 RID: 1768 RVA: 0x0001D316 File Offset: 0x0001B516
		// (set) Token: 0x060006E9 RID: 1769 RVA: 0x0001D31E File Offset: 0x0001B51E
		public MemberSerialization MemberSerialization { get; set; }

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060006EA RID: 1770 RVA: 0x0001D327 File Offset: 0x0001B527
		// (set) Token: 0x060006EB RID: 1771 RVA: 0x0001D32F File Offset: 0x0001B52F
		public Required? ItemRequired { get; set; }

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060006EC RID: 1772 RVA: 0x0001D338 File Offset: 0x0001B538
		// (set) Token: 0x060006ED RID: 1773 RVA: 0x0001D340 File Offset: 0x0001B540
		public NullValueHandling? ItemNullValueHandling { get; set; }

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x0001D349 File Offset: 0x0001B549
		public JsonPropertyCollection Properties { get; }

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x0001D351 File Offset: 0x0001B551
		public JsonPropertyCollection CreatorParameters
		{
			get
			{
				if (this._creatorParameters == null)
				{
					this._creatorParameters = new JsonPropertyCollection(base.UnderlyingType);
				}
				return this._creatorParameters;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x0001D372 File Offset: 0x0001B572
		// (set) Token: 0x060006F1 RID: 1777 RVA: 0x0001D37A File Offset: 0x0001B57A
		public ObjectConstructor<object> OverrideCreator
		{
			get
			{
				return this._overrideCreator;
			}
			set
			{
				this._overrideCreator = value;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060006F2 RID: 1778 RVA: 0x0001D383 File Offset: 0x0001B583
		// (set) Token: 0x060006F3 RID: 1779 RVA: 0x0001D38B File Offset: 0x0001B58B
		internal ObjectConstructor<object> ParameterizedCreator
		{
			get
			{
				return this._parameterizedCreator;
			}
			set
			{
				this._parameterizedCreator = value;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x0001D394 File Offset: 0x0001B594
		// (set) Token: 0x060006F5 RID: 1781 RVA: 0x0001D39C File Offset: 0x0001B59C
		public ExtensionDataSetter ExtensionDataSetter { get; set; }

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x0001D3A5 File Offset: 0x0001B5A5
		// (set) Token: 0x060006F7 RID: 1783 RVA: 0x0001D3AD File Offset: 0x0001B5AD
		public ExtensionDataGetter ExtensionDataGetter { get; set; }

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060006F8 RID: 1784 RVA: 0x0001D3B6 File Offset: 0x0001B5B6
		// (set) Token: 0x060006F9 RID: 1785 RVA: 0x0001D3BE File Offset: 0x0001B5BE
		public Type ExtensionDataValueType
		{
			get
			{
				return this._extensionDataValueType;
			}
			set
			{
				this._extensionDataValueType = value;
				this.ExtensionDataIsJToken = (value != null && typeof(JToken).IsAssignableFrom(value));
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060006FA RID: 1786 RVA: 0x0001D3E9 File Offset: 0x0001B5E9
		// (set) Token: 0x060006FB RID: 1787 RVA: 0x0001D3F1 File Offset: 0x0001B5F1
		public Func<string, string> ExtensionDataNameResolver { get; set; }

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060006FC RID: 1788 RVA: 0x0001D3FC File Offset: 0x0001B5FC
		internal bool HasRequiredOrDefaultValueProperties
		{
			get
			{
				if (this._hasRequiredOrDefaultValueProperties == null)
				{
					this._hasRequiredOrDefaultValueProperties = new bool?(false);
					if (this.ItemRequired.GetValueOrDefault(Required.Default) != Required.Default)
					{
						this._hasRequiredOrDefaultValueProperties = new bool?(true);
					}
					else
					{
						foreach (JsonProperty jsonProperty in this.Properties)
						{
							if (jsonProperty.Required == Required.Default)
							{
								DefaultValueHandling? defaultValueHandling = jsonProperty.DefaultValueHandling & DefaultValueHandling.Populate;
								DefaultValueHandling defaultValueHandling2 = DefaultValueHandling.Populate;
								if (!(defaultValueHandling.GetValueOrDefault() == defaultValueHandling2 & defaultValueHandling != null))
								{
									continue;
								}
							}
							this._hasRequiredOrDefaultValueProperties = new bool?(true);
							break;
						}
					}
				}
				return this._hasRequiredOrDefaultValueProperties.GetValueOrDefault();
			}
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x0001D4E8 File Offset: 0x0001B6E8
		public JsonObjectContract(Type underlyingType) : base(underlyingType)
		{
			this.ContractType = JsonContractType.Object;
			this.Properties = new JsonPropertyCollection(base.UnderlyingType);
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x0001D509 File Offset: 0x0001B709
		[SecuritySafeCritical]
		internal object GetUninitializedObject()
		{
			if (!JsonTypeReflector.FullyTrusted)
			{
				throw new JsonException("Insufficient permissions. Creating an uninitialized '{0}' type requires full trust.".FormatWith(CultureInfo.InvariantCulture, this.NonNullableUnderlyingType));
			}
			return FormatterServices.GetUninitializedObject(this.NonNullableUnderlyingType);
		}

		// Token: 0x04000279 RID: 633
		internal bool ExtensionDataIsJToken;

		// Token: 0x0400027A RID: 634
		private bool? _hasRequiredOrDefaultValueProperties;

		// Token: 0x0400027B RID: 635
		private ObjectConstructor<object> _overrideCreator;

		// Token: 0x0400027C RID: 636
		private ObjectConstructor<object> _parameterizedCreator;

		// Token: 0x0400027D RID: 637
		private JsonPropertyCollection _creatorParameters;

		// Token: 0x0400027E RID: 638
		private Type _extensionDataValueType;
	}
}
