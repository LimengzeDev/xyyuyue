using System;
using System.Collections;
using System.Runtime.Serialization;
using System.Security;
using System.Xml;

namespace log4net.Util
{
	// Token: 0x02000109 RID: 265
	[Serializable]
	public class ReadOnlyPropertiesDictionary : ISerializable, IDictionary, ICollection, IEnumerable
	{
		// Token: 0x0600079F RID: 1951 RVA: 0x0001EBA3 File Offset: 0x0001CDA3
		public ReadOnlyPropertiesDictionary()
		{
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x0001EBBC File Offset: 0x0001CDBC
		public ReadOnlyPropertiesDictionary(ReadOnlyPropertiesDictionary propertiesDictionary)
		{
			foreach (object obj in ((IEnumerable)propertiesDictionary))
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this.InnerHashtable.Add(dictionaryEntry.Key, dictionaryEntry.Value);
			}
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x0001EC44 File Offset: 0x0001CE44
		protected ReadOnlyPropertiesDictionary(SerializationInfo info, StreamingContext context)
		{
			foreach (SerializationEntry serializationEntry in info)
			{
				this.InnerHashtable[XmlConvert.DecodeName(serializationEntry.Name)] = serializationEntry.Value;
			}
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x0001ECA4 File Offset: 0x0001CEA4
		public string[] GetKeys()
		{
			string[] array = new string[this.InnerHashtable.Count];
			this.InnerHashtable.Keys.CopyTo(array, 0);
			return array;
		}

		// Token: 0x17000196 RID: 406
		public virtual object this[string key]
		{
			get
			{
				return this.InnerHashtable[key];
			}
			set
			{
				throw new NotSupportedException("This is a Read Only Dictionary and can not be modified");
			}
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x0001ED08 File Offset: 0x0001CF08
		public bool Contains(string key)
		{
			return this.InnerHashtable.Contains(key);
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060007A6 RID: 1958 RVA: 0x0001ED28 File Offset: 0x0001CF28
		protected Hashtable InnerHashtable
		{
			get
			{
				return this.m_hashtable;
			}
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x0001ED40 File Offset: 0x0001CF40
		[SecurityCritical]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			foreach (object obj in this.InnerHashtable)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text = dictionaryEntry.Key as string;
				object value = dictionaryEntry.Value;
				if (text != null && value != null && value.GetType().IsSerializable)
				{
					info.AddValue(XmlConvert.EncodeLocalName(text), value);
				}
			}
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x0001EDE8 File Offset: 0x0001CFE8
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return this.InnerHashtable.GetEnumerator();
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x0001EE05 File Offset: 0x0001D005
		void IDictionary.Remove(object key)
		{
			throw new NotSupportedException("This is a Read Only Dictionary and can not be modified");
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x0001EE14 File Offset: 0x0001D014
		bool IDictionary.Contains(object key)
		{
			return this.InnerHashtable.Contains(key);
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x0001EE32 File Offset: 0x0001D032
		public virtual void Clear()
		{
			throw new NotSupportedException("This is a Read Only Dictionary and can not be modified");
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x0001EE3F File Offset: 0x0001D03F
		void IDictionary.Add(object key, object value)
		{
			throw new NotSupportedException("This is a Read Only Dictionary and can not be modified");
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060007AD RID: 1965 RVA: 0x0001EE4C File Offset: 0x0001D04C
		bool IDictionary.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000199 RID: 409
		object IDictionary.this[object key]
		{
			get
			{
				if (!(key is string))
				{
					throw new ArgumentException("key must be a string");
				}
				return this.InnerHashtable[key];
			}
			set
			{
				throw new NotSupportedException("This is a Read Only Dictionary and can not be modified");
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060007B0 RID: 1968 RVA: 0x0001EEA4 File Offset: 0x0001D0A4
		ICollection IDictionary.Values
		{
			get
			{
				return this.InnerHashtable.Values;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060007B1 RID: 1969 RVA: 0x0001EEC4 File Offset: 0x0001D0C4
		ICollection IDictionary.Keys
		{
			get
			{
				return this.InnerHashtable.Keys;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x0001EEE4 File Offset: 0x0001D0E4
		bool IDictionary.IsFixedSize
		{
			get
			{
				return this.InnerHashtable.IsFixedSize;
			}
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x0001EF01 File Offset: 0x0001D101
		void ICollection.CopyTo(Array array, int index)
		{
			this.InnerHashtable.CopyTo(array, index);
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x0001EF14 File Offset: 0x0001D114
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.InnerHashtable.IsSynchronized;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060007B5 RID: 1973 RVA: 0x0001EF34 File Offset: 0x0001D134
		public int Count
		{
			get
			{
				return this.InnerHashtable.Count;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x0001EF54 File Offset: 0x0001D154
		object ICollection.SyncRoot
		{
			get
			{
				return this.InnerHashtable.SyncRoot;
			}
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x0001EF74 File Offset: 0x0001D174
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)this.InnerHashtable).GetEnumerator();
		}

		// Token: 0x040002DF RID: 735
		private Hashtable m_hashtable = new Hashtable();
	}
}
