using System;
using System.Collections;
using System.Runtime.Serialization;

namespace log4net.Util
{
	// Token: 0x0200010A RID: 266
	[Serializable]
	public sealed class PropertiesDictionary : ReadOnlyPropertiesDictionary, ISerializable, IDictionary, ICollection, IEnumerable
	{
		// Token: 0x060007B8 RID: 1976 RVA: 0x0001EF91 File Offset: 0x0001D191
		public PropertiesDictionary()
		{
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x0001EF9C File Offset: 0x0001D19C
		public PropertiesDictionary(ReadOnlyPropertiesDictionary propertiesDictionary) : base(propertiesDictionary)
		{
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x0001EFA8 File Offset: 0x0001D1A8
		private PropertiesDictionary(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x170001A0 RID: 416
		public override object this[string key]
		{
			get
			{
				return base.InnerHashtable[key];
			}
			set
			{
				base.InnerHashtable[key] = value;
			}
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x0001EFE7 File Offset: 0x0001D1E7
		public void Remove(string key)
		{
			base.InnerHashtable.Remove(key);
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x0001EFF8 File Offset: 0x0001D1F8
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return base.InnerHashtable.GetEnumerator();
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x0001F015 File Offset: 0x0001D215
		void IDictionary.Remove(object key)
		{
			base.InnerHashtable.Remove(key);
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x0001F028 File Offset: 0x0001D228
		bool IDictionary.Contains(object key)
		{
			return base.InnerHashtable.Contains(key);
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x0001F046 File Offset: 0x0001D246
		public override void Clear()
		{
			base.InnerHashtable.Clear();
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x0001F058 File Offset: 0x0001D258
		void IDictionary.Add(object key, object value)
		{
			if (!(key is string))
			{
				throw new ArgumentException("key must be a string", "key");
			}
			base.InnerHashtable.Add(key, value);
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x0001F094 File Offset: 0x0001D294
		bool IDictionary.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001A2 RID: 418
		object IDictionary.this[object key]
		{
			get
			{
				if (!(key is string))
				{
					throw new ArgumentException("key must be a string", "key");
				}
				return base.InnerHashtable[key];
			}
			set
			{
				if (!(key is string))
				{
					throw new ArgumentException("key must be a string", "key");
				}
				base.InnerHashtable[key] = value;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x0001F120 File Offset: 0x0001D320
		ICollection IDictionary.Values
		{
			get
			{
				return base.InnerHashtable.Values;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x0001F140 File Offset: 0x0001D340
		ICollection IDictionary.Keys
		{
			get
			{
				return base.InnerHashtable.Keys;
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060007C8 RID: 1992 RVA: 0x0001F160 File Offset: 0x0001D360
		bool IDictionary.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x0001F173 File Offset: 0x0001D373
		void ICollection.CopyTo(Array array, int index)
		{
			base.InnerHashtable.CopyTo(array, index);
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060007CA RID: 1994 RVA: 0x0001F184 File Offset: 0x0001D384
		bool ICollection.IsSynchronized
		{
			get
			{
				return base.InnerHashtable.IsSynchronized;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060007CB RID: 1995 RVA: 0x0001F1A4 File Offset: 0x0001D3A4
		object ICollection.SyncRoot
		{
			get
			{
				return base.InnerHashtable.SyncRoot;
			}
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x0001F1C4 File Offset: 0x0001D3C4
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)base.InnerHashtable).GetEnumerator();
		}
	}
}
