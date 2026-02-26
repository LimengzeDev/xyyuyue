using System;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x020000BB RID: 187
	public class JsonMergeSettings
	{
		// Token: 0x06000A97 RID: 2711 RVA: 0x0002AD81 File Offset: 0x00028F81
		public JsonMergeSettings()
		{
			this._propertyNameComparison = StringComparison.Ordinal;
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000A98 RID: 2712 RVA: 0x0002AD90 File Offset: 0x00028F90
		// (set) Token: 0x06000A99 RID: 2713 RVA: 0x0002AD98 File Offset: 0x00028F98
		public MergeArrayHandling MergeArrayHandling
		{
			get
			{
				return this._mergeArrayHandling;
			}
			set
			{
				if (value < MergeArrayHandling.Concat || value > MergeArrayHandling.Merge)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._mergeArrayHandling = value;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000A9A RID: 2714 RVA: 0x0002ADB4 File Offset: 0x00028FB4
		// (set) Token: 0x06000A9B RID: 2715 RVA: 0x0002ADBC File Offset: 0x00028FBC
		public MergeNullValueHandling MergeNullValueHandling
		{
			get
			{
				return this._mergeNullValueHandling;
			}
			set
			{
				if (value < MergeNullValueHandling.Ignore || value > MergeNullValueHandling.Merge)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._mergeNullValueHandling = value;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000A9C RID: 2716 RVA: 0x0002ADD8 File Offset: 0x00028FD8
		// (set) Token: 0x06000A9D RID: 2717 RVA: 0x0002ADE0 File Offset: 0x00028FE0
		public StringComparison PropertyNameComparison
		{
			get
			{
				return this._propertyNameComparison;
			}
			set
			{
				if (value < StringComparison.CurrentCulture || value > StringComparison.OrdinalIgnoreCase)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._propertyNameComparison = value;
			}
		}

		// Token: 0x0400036B RID: 875
		private MergeArrayHandling _mergeArrayHandling;

		// Token: 0x0400036C RID: 876
		private MergeNullValueHandling _mergeNullValueHandling;

		// Token: 0x0400036D RID: 877
		private StringComparison _propertyNameComparison;
	}
}
