using System;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200007D RID: 125
	public class JsonContainerContract : JsonContract
	{
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x0001C799 File Offset: 0x0001A999
		// (set) Token: 0x06000684 RID: 1668 RVA: 0x0001C7A1 File Offset: 0x0001A9A1
		internal JsonContract ItemContract
		{
			get
			{
				return this._itemContract;
			}
			set
			{
				this._itemContract = value;
				if (this._itemContract != null)
				{
					this._finalItemContract = (this._itemContract.UnderlyingType.IsSealed() ? this._itemContract : null);
					return;
				}
				this._finalItemContract = null;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x0001C7DB File Offset: 0x0001A9DB
		internal JsonContract FinalItemContract
		{
			get
			{
				return this._finalItemContract;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x0001C7E3 File Offset: 0x0001A9E3
		// (set) Token: 0x06000687 RID: 1671 RVA: 0x0001C7EB File Offset: 0x0001A9EB
		public JsonConverter ItemConverter { get; set; }

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x0001C7F4 File Offset: 0x0001A9F4
		// (set) Token: 0x06000689 RID: 1673 RVA: 0x0001C7FC File Offset: 0x0001A9FC
		public bool? ItemIsReference { get; set; }

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600068A RID: 1674 RVA: 0x0001C805 File Offset: 0x0001AA05
		// (set) Token: 0x0600068B RID: 1675 RVA: 0x0001C80D File Offset: 0x0001AA0D
		public ReferenceLoopHandling? ItemReferenceLoopHandling { get; set; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x0001C816 File Offset: 0x0001AA16
		// (set) Token: 0x0600068D RID: 1677 RVA: 0x0001C81E File Offset: 0x0001AA1E
		public TypeNameHandling? ItemTypeNameHandling { get; set; }

		// Token: 0x0600068E RID: 1678 RVA: 0x0001C828 File Offset: 0x0001AA28
		internal JsonContainerContract(Type underlyingType) : base(underlyingType)
		{
			JsonContainerAttribute cachedAttribute = JsonTypeReflector.GetCachedAttribute<JsonContainerAttribute>(underlyingType);
			if (cachedAttribute != null)
			{
				if (cachedAttribute.ItemConverterType != null)
				{
					this.ItemConverter = JsonTypeReflector.CreateJsonConverterInstance(cachedAttribute.ItemConverterType, cachedAttribute.ItemConverterParameters);
				}
				this.ItemIsReference = cachedAttribute._itemIsReference;
				this.ItemReferenceLoopHandling = cachedAttribute._itemReferenceLoopHandling;
				this.ItemTypeNameHandling = cachedAttribute._itemTypeNameHandling;
			}
		}

		// Token: 0x04000238 RID: 568
		private JsonContract _itemContract;

		// Token: 0x04000239 RID: 569
		private JsonContract _finalItemContract;
	}
}
