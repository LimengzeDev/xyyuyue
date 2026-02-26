using System;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200008B RID: 139
	public class JsonProperty
	{
		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000703 RID: 1795 RVA: 0x0001D6A4 File Offset: 0x0001B8A4
		// (set) Token: 0x06000704 RID: 1796 RVA: 0x0001D6AC File Offset: 0x0001B8AC
		internal JsonContract PropertyContract { get; set; }

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000705 RID: 1797 RVA: 0x0001D6B5 File Offset: 0x0001B8B5
		// (set) Token: 0x06000706 RID: 1798 RVA: 0x0001D6BD File Offset: 0x0001B8BD
		public string PropertyName
		{
			get
			{
				return this._propertyName;
			}
			set
			{
				this._propertyName = value;
				this._skipPropertyNameEscape = !JavaScriptUtils.ShouldEscapeJavaScriptString(this._propertyName, JavaScriptUtils.HtmlCharEscapeFlags);
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000707 RID: 1799 RVA: 0x0001D6DF File Offset: 0x0001B8DF
		// (set) Token: 0x06000708 RID: 1800 RVA: 0x0001D6E7 File Offset: 0x0001B8E7
		public Type DeclaringType { get; set; }

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000709 RID: 1801 RVA: 0x0001D6F0 File Offset: 0x0001B8F0
		// (set) Token: 0x0600070A RID: 1802 RVA: 0x0001D6F8 File Offset: 0x0001B8F8
		public int? Order { get; set; }

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x0001D701 File Offset: 0x0001B901
		// (set) Token: 0x0600070C RID: 1804 RVA: 0x0001D709 File Offset: 0x0001B909
		public string UnderlyingName { get; set; }

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x0001D712 File Offset: 0x0001B912
		// (set) Token: 0x0600070E RID: 1806 RVA: 0x0001D71A File Offset: 0x0001B91A
		public IValueProvider ValueProvider { get; set; }

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600070F RID: 1807 RVA: 0x0001D723 File Offset: 0x0001B923
		// (set) Token: 0x06000710 RID: 1808 RVA: 0x0001D72B File Offset: 0x0001B92B
		public IAttributeProvider AttributeProvider { get; set; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000711 RID: 1809 RVA: 0x0001D734 File Offset: 0x0001B934
		// (set) Token: 0x06000712 RID: 1810 RVA: 0x0001D73C File Offset: 0x0001B93C
		public Type PropertyType
		{
			get
			{
				return this._propertyType;
			}
			set
			{
				if (this._propertyType != value)
				{
					this._propertyType = value;
					this._hasGeneratedDefaultValue = false;
				}
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000713 RID: 1811 RVA: 0x0001D75A File Offset: 0x0001B95A
		// (set) Token: 0x06000714 RID: 1812 RVA: 0x0001D762 File Offset: 0x0001B962
		public JsonConverter Converter { get; set; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000715 RID: 1813 RVA: 0x0001D76B File Offset: 0x0001B96B
		// (set) Token: 0x06000716 RID: 1814 RVA: 0x0001D773 File Offset: 0x0001B973
		[Obsolete("MemberConverter is obsolete. Use Converter instead.")]
		public JsonConverter MemberConverter
		{
			get
			{
				return this.Converter;
			}
			set
			{
				this.Converter = value;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000717 RID: 1815 RVA: 0x0001D77C File Offset: 0x0001B97C
		// (set) Token: 0x06000718 RID: 1816 RVA: 0x0001D784 File Offset: 0x0001B984
		public bool Ignored { get; set; }

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000719 RID: 1817 RVA: 0x0001D78D File Offset: 0x0001B98D
		// (set) Token: 0x0600071A RID: 1818 RVA: 0x0001D795 File Offset: 0x0001B995
		public bool Readable { get; set; }

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600071B RID: 1819 RVA: 0x0001D79E File Offset: 0x0001B99E
		// (set) Token: 0x0600071C RID: 1820 RVA: 0x0001D7A6 File Offset: 0x0001B9A6
		public bool Writable { get; set; }

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600071D RID: 1821 RVA: 0x0001D7AF File Offset: 0x0001B9AF
		// (set) Token: 0x0600071E RID: 1822 RVA: 0x0001D7B7 File Offset: 0x0001B9B7
		public bool HasMemberAttribute { get; set; }

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600071F RID: 1823 RVA: 0x0001D7C0 File Offset: 0x0001B9C0
		// (set) Token: 0x06000720 RID: 1824 RVA: 0x0001D7D2 File Offset: 0x0001B9D2
		public object DefaultValue
		{
			get
			{
				if (!this._hasExplicitDefaultValue)
				{
					return null;
				}
				return this._defaultValue;
			}
			set
			{
				this._hasExplicitDefaultValue = true;
				this._defaultValue = value;
			}
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x0001D7E2 File Offset: 0x0001B9E2
		internal object GetResolvedDefaultValue()
		{
			if (this._propertyType == null)
			{
				return null;
			}
			if (!this._hasExplicitDefaultValue && !this._hasGeneratedDefaultValue)
			{
				this._defaultValue = ReflectionUtils.GetDefaultValue(this.PropertyType);
				this._hasGeneratedDefaultValue = true;
			}
			return this._defaultValue;
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000722 RID: 1826 RVA: 0x0001D824 File Offset: 0x0001BA24
		// (set) Token: 0x06000723 RID: 1827 RVA: 0x0001D84A File Offset: 0x0001BA4A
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

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000724 RID: 1828 RVA: 0x0001D858 File Offset: 0x0001BA58
		// (set) Token: 0x06000725 RID: 1829 RVA: 0x0001D860 File Offset: 0x0001BA60
		public bool? IsReference { get; set; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000726 RID: 1830 RVA: 0x0001D869 File Offset: 0x0001BA69
		// (set) Token: 0x06000727 RID: 1831 RVA: 0x0001D871 File Offset: 0x0001BA71
		public NullValueHandling? NullValueHandling { get; set; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000728 RID: 1832 RVA: 0x0001D87A File Offset: 0x0001BA7A
		// (set) Token: 0x06000729 RID: 1833 RVA: 0x0001D882 File Offset: 0x0001BA82
		public DefaultValueHandling? DefaultValueHandling { get; set; }

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600072A RID: 1834 RVA: 0x0001D88B File Offset: 0x0001BA8B
		// (set) Token: 0x0600072B RID: 1835 RVA: 0x0001D893 File Offset: 0x0001BA93
		public ReferenceLoopHandling? ReferenceLoopHandling { get; set; }

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x0001D89C File Offset: 0x0001BA9C
		// (set) Token: 0x0600072D RID: 1837 RVA: 0x0001D8A4 File Offset: 0x0001BAA4
		public ObjectCreationHandling? ObjectCreationHandling { get; set; }

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x0001D8AD File Offset: 0x0001BAAD
		// (set) Token: 0x0600072F RID: 1839 RVA: 0x0001D8B5 File Offset: 0x0001BAB5
		public TypeNameHandling? TypeNameHandling { get; set; }

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000730 RID: 1840 RVA: 0x0001D8BE File Offset: 0x0001BABE
		// (set) Token: 0x06000731 RID: 1841 RVA: 0x0001D8C6 File Offset: 0x0001BAC6
		public Predicate<object> ShouldSerialize { get; set; }

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000732 RID: 1842 RVA: 0x0001D8CF File Offset: 0x0001BACF
		// (set) Token: 0x06000733 RID: 1843 RVA: 0x0001D8D7 File Offset: 0x0001BAD7
		public Predicate<object> ShouldDeserialize { get; set; }

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000734 RID: 1844 RVA: 0x0001D8E0 File Offset: 0x0001BAE0
		// (set) Token: 0x06000735 RID: 1845 RVA: 0x0001D8E8 File Offset: 0x0001BAE8
		public Predicate<object> GetIsSpecified { get; set; }

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000736 RID: 1846 RVA: 0x0001D8F1 File Offset: 0x0001BAF1
		// (set) Token: 0x06000737 RID: 1847 RVA: 0x0001D8F9 File Offset: 0x0001BAF9
		public Action<object, object> SetIsSpecified { get; set; }

		// Token: 0x06000738 RID: 1848 RVA: 0x0001D902 File Offset: 0x0001BB02
		public override string ToString()
		{
			return this.PropertyName;
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000739 RID: 1849 RVA: 0x0001D90A File Offset: 0x0001BB0A
		// (set) Token: 0x0600073A RID: 1850 RVA: 0x0001D912 File Offset: 0x0001BB12
		public JsonConverter ItemConverter { get; set; }

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x0600073B RID: 1851 RVA: 0x0001D91B File Offset: 0x0001BB1B
		// (set) Token: 0x0600073C RID: 1852 RVA: 0x0001D923 File Offset: 0x0001BB23
		public bool? ItemIsReference { get; set; }

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600073D RID: 1853 RVA: 0x0001D92C File Offset: 0x0001BB2C
		// (set) Token: 0x0600073E RID: 1854 RVA: 0x0001D934 File Offset: 0x0001BB34
		public TypeNameHandling? ItemTypeNameHandling { get; set; }

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x0001D93D File Offset: 0x0001BB3D
		// (set) Token: 0x06000740 RID: 1856 RVA: 0x0001D945 File Offset: 0x0001BB45
		public ReferenceLoopHandling? ItemReferenceLoopHandling { get; set; }

		// Token: 0x06000741 RID: 1857 RVA: 0x0001D94E File Offset: 0x0001BB4E
		internal void WritePropertyName(JsonWriter writer)
		{
			if (this._skipPropertyNameEscape)
			{
				writer.WritePropertyName(this.PropertyName, false);
				return;
			}
			writer.WritePropertyName(this.PropertyName);
		}

		// Token: 0x04000281 RID: 641
		internal Required? _required;

		// Token: 0x04000282 RID: 642
		internal bool _hasExplicitDefaultValue;

		// Token: 0x04000283 RID: 643
		private object _defaultValue;

		// Token: 0x04000284 RID: 644
		private bool _hasGeneratedDefaultValue;

		// Token: 0x04000285 RID: 645
		private string _propertyName;

		// Token: 0x04000286 RID: 646
		internal bool _skipPropertyNameEscape;

		// Token: 0x04000287 RID: 647
		private Type _propertyType;
	}
}
