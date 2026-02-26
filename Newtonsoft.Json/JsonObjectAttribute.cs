using System;

namespace Newtonsoft.Json
{
	// Token: 0x0200001C RID: 28
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface, AllowMultiple = false)]
	public sealed class JsonObjectAttribute : JsonContainerAttribute
	{
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00003004 File Offset: 0x00001204
		// (set) Token: 0x06000098 RID: 152 RVA: 0x0000300C File Offset: 0x0000120C
		public MemberSerialization MemberSerialization
		{
			get
			{
				return this._memberSerialization;
			}
			set
			{
				this._memberSerialization = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00003018 File Offset: 0x00001218
		// (set) Token: 0x0600009A RID: 154 RVA: 0x0000303E File Offset: 0x0000123E
		public NullValueHandling ItemNullValueHandling
		{
			get
			{
				NullValueHandling? itemNullValueHandling = this._itemNullValueHandling;
				if (itemNullValueHandling == null)
				{
					return NullValueHandling.Include;
				}
				return itemNullValueHandling.GetValueOrDefault();
			}
			set
			{
				this._itemNullValueHandling = new NullValueHandling?(value);
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600009B RID: 155 RVA: 0x0000304C File Offset: 0x0000124C
		// (set) Token: 0x0600009C RID: 156 RVA: 0x00003072 File Offset: 0x00001272
		public Required ItemRequired
		{
			get
			{
				Required? itemRequired = this._itemRequired;
				if (itemRequired == null)
				{
					return Required.Default;
				}
				return itemRequired.GetValueOrDefault();
			}
			set
			{
				this._itemRequired = new Required?(value);
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00003080 File Offset: 0x00001280
		public JsonObjectAttribute()
		{
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00003088 File Offset: 0x00001288
		public JsonObjectAttribute(MemberSerialization memberSerialization)
		{
			this.MemberSerialization = memberSerialization;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00003097 File Offset: 0x00001297
		public JsonObjectAttribute(string id) : base(id)
		{
		}

		// Token: 0x0400003C RID: 60
		private MemberSerialization _memberSerialization;

		// Token: 0x0400003D RID: 61
		internal Required? _itemRequired;

		// Token: 0x0400003E RID: 62
		internal NullValueHandling? _itemNullValueHandling;
	}
}
