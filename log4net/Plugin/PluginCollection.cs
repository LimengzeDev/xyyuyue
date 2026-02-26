using System;
using System.Collections;
using log4net.Util;

namespace log4net.Plugin
{
	// Token: 0x020000B9 RID: 185
	public class PluginCollection : IList, ICollection, IEnumerable, ICloneable
	{
		// Token: 0x06000525 RID: 1317 RVA: 0x0001521C File Offset: 0x0001341C
		public static PluginCollection ReadOnly(PluginCollection list)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			return new PluginCollection.ReadOnlyPluginCollection(list);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0001524A File Offset: 0x0001344A
		public PluginCollection()
		{
			this.m_array = new IPlugin[16];
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00015270 File Offset: 0x00013470
		public PluginCollection(int capacity)
		{
			this.m_array = new IPlugin[capacity];
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00015295 File Offset: 0x00013495
		public PluginCollection(PluginCollection c)
		{
			this.m_array = new IPlugin[c.Count];
			this.AddRange(c);
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x000152C7 File Offset: 0x000134C7
		public PluginCollection(IPlugin[] a)
		{
			this.m_array = new IPlugin[a.Length];
			this.AddRange(a);
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x000152F6 File Offset: 0x000134F6
		public PluginCollection(ICollection col)
		{
			this.m_array = new IPlugin[col.Count];
			this.AddRange(col);
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00015328 File Offset: 0x00013528
		protected internal PluginCollection(PluginCollection.Tag tag)
		{
			this.m_array = null;
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x00015348 File Offset: 0x00013548
		public virtual int Count
		{
			get
			{
				return this.m_count;
			}
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x00015360 File Offset: 0x00013560
		public virtual void CopyTo(IPlugin[] array)
		{
			this.CopyTo(array, 0);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0001536C File Offset: 0x0001356C
		public virtual void CopyTo(IPlugin[] array, int start)
		{
			if (this.m_count > array.GetUpperBound(0) + 1 - start)
			{
				throw new ArgumentException("Destination array was not long enough.");
			}
			Array.Copy(this.m_array, 0, array, start, this.m_count);
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x000153B8 File Offset: 0x000135B8
		public virtual bool IsSynchronized
		{
			get
			{
				return this.m_array.IsSynchronized;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x000153D8 File Offset: 0x000135D8
		public virtual object SyncRoot
		{
			get
			{
				return this.m_array.SyncRoot;
			}
		}

		// Token: 0x1700011F RID: 287
		public virtual IPlugin this[int index]
		{
			get
			{
				this.ValidateIndex(index);
				return this.m_array[index];
			}
			set
			{
				this.ValidateIndex(index);
				this.m_version++;
				this.m_array[index] = value;
			}
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0001543C File Offset: 0x0001363C
		public virtual int Add(IPlugin item)
		{
			if (this.m_count == this.m_array.Length)
			{
				this.EnsureCapacity(this.m_count + 1);
			}
			this.m_array[this.m_count] = item;
			this.m_version++;
			return this.m_count++;
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x000154A3 File Offset: 0x000136A3
		public virtual void Clear()
		{
			this.m_version++;
			this.m_array = new IPlugin[16];
			this.m_count = 0;
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x000154C8 File Offset: 0x000136C8
		public virtual object Clone()
		{
			PluginCollection pluginCollection = new PluginCollection(this.m_count);
			Array.Copy(this.m_array, 0, pluginCollection.m_array, 0, this.m_count);
			pluginCollection.m_count = this.m_count;
			pluginCollection.m_version = this.m_version;
			return pluginCollection;
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0001551C File Offset: 0x0001371C
		public virtual bool Contains(IPlugin item)
		{
			for (int num = 0; num != this.m_count; num++)
			{
				if (this.m_array[num].Equals(item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x00015564 File Offset: 0x00013764
		public virtual int IndexOf(IPlugin item)
		{
			for (int num = 0; num != this.m_count; num++)
			{
				if (this.m_array[num].Equals(item))
				{
					return num;
				}
			}
			return -1;
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x000155AC File Offset: 0x000137AC
		public virtual void Insert(int index, IPlugin item)
		{
			this.ValidateIndex(index, true);
			if (this.m_count == this.m_array.Length)
			{
				this.EnsureCapacity(this.m_count + 1);
			}
			if (index < this.m_count)
			{
				Array.Copy(this.m_array, index, this.m_array, index + 1, this.m_count - index);
			}
			this.m_array[index] = item;
			this.m_count++;
			this.m_version++;
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00015640 File Offset: 0x00013840
		public virtual void Remove(IPlugin item)
		{
			int num = this.IndexOf(item);
			if (num < 0)
			{
				throw new ArgumentException("Cannot remove the specified item because it was not found in the specified Collection.");
			}
			this.m_version++;
			this.RemoveAt(num);
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00015684 File Offset: 0x00013884
		public virtual void RemoveAt(int index)
		{
			this.ValidateIndex(index);
			this.m_count--;
			if (index < this.m_count)
			{
				Array.Copy(this.m_array, index + 1, this.m_array, index, this.m_count - index);
			}
			IPlugin[] sourceArray = new IPlugin[1];
			Array.Copy(sourceArray, 0, this.m_array, this.m_count, 1);
			this.m_version++;
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x00015704 File Offset: 0x00013904
		public virtual bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x00015718 File Offset: 0x00013918
		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0001572C File Offset: 0x0001392C
		public virtual PluginCollection.IPluginCollectionEnumerator GetEnumerator()
		{
			return new PluginCollection.Enumerator(this);
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x00015744 File Offset: 0x00013944
		// (set) Token: 0x0600053F RID: 1343 RVA: 0x00015760 File Offset: 0x00013960
		public virtual int Capacity
		{
			get
			{
				return this.m_array.Length;
			}
			set
			{
				if (value < this.m_count)
				{
					value = this.m_count;
				}
				if (value != this.m_array.Length)
				{
					if (value > 0)
					{
						IPlugin[] array = new IPlugin[value];
						Array.Copy(this.m_array, 0, array, 0, this.m_count);
						this.m_array = array;
					}
					else
					{
						this.m_array = new IPlugin[16];
					}
				}
			}
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x000157DC File Offset: 0x000139DC
		public virtual int AddRange(PluginCollection x)
		{
			if (this.m_count + x.Count >= this.m_array.Length)
			{
				this.EnsureCapacity(this.m_count + x.Count);
			}
			Array.Copy(x.m_array, 0, this.m_array, this.m_count, x.Count);
			this.m_count += x.Count;
			this.m_version++;
			return this.m_count;
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00015868 File Offset: 0x00013A68
		public virtual int AddRange(IPlugin[] x)
		{
			if (this.m_count + x.Length >= this.m_array.Length)
			{
				this.EnsureCapacity(this.m_count + x.Length);
			}
			Array.Copy(x, 0, this.m_array, this.m_count, x.Length);
			this.m_count += x.Length;
			this.m_version++;
			return this.m_count;
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x000158E0 File Offset: 0x00013AE0
		public virtual int AddRange(ICollection col)
		{
			if (this.m_count + col.Count >= this.m_array.Length)
			{
				this.EnsureCapacity(this.m_count + col.Count);
			}
			foreach (object obj in col)
			{
				this.Add((IPlugin)obj);
			}
			return this.m_count;
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00015980 File Offset: 0x00013B80
		public virtual void TrimToSize()
		{
			this.Capacity = this.m_count;
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x00015990 File Offset: 0x00013B90
		private void ValidateIndex(int i)
		{
			this.ValidateIndex(i, false);
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x0001599C File Offset: 0x00013B9C
		private void ValidateIndex(int i, bool allowEqualEnd)
		{
			int num = allowEqualEnd ? this.m_count : (this.m_count - 1);
			if (i < 0 || i > num)
			{
				throw SystemInfo.CreateArgumentOutOfRangeException("i", i, "Index was out of range. Must be non-negative and less than the size of the collection. [" + i + "] Specified argument was out of the range of valid values.");
			}
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x000159F8 File Offset: 0x00013BF8
		private void EnsureCapacity(int min)
		{
			int num = (this.m_array.Length == 0) ? 16 : (this.m_array.Length * 2);
			if (num < min)
			{
				num = min;
			}
			this.Capacity = num;
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00015A36 File Offset: 0x00013C36
		void ICollection.CopyTo(Array array, int start)
		{
			Array.Copy(this.m_array, 0, array, start, this.m_count);
		}

		// Token: 0x17000123 RID: 291
		object IList.this[int i]
		{
			get
			{
				return this[i];
			}
			set
			{
				this[i] = (IPlugin)value;
			}
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00015A7C File Offset: 0x00013C7C
		int IList.Add(object x)
		{
			return this.Add((IPlugin)x);
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00015A9C File Offset: 0x00013C9C
		bool IList.Contains(object x)
		{
			return this.Contains((IPlugin)x);
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00015ABC File Offset: 0x00013CBC
		int IList.IndexOf(object x)
		{
			return this.IndexOf((IPlugin)x);
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00015ADA File Offset: 0x00013CDA
		void IList.Insert(int pos, object x)
		{
			this.Insert(pos, (IPlugin)x);
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x00015AEB File Offset: 0x00013CEB
		void IList.Remove(object x)
		{
			this.Remove((IPlugin)x);
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x00015AFB File Offset: 0x00013CFB
		void IList.RemoveAt(int pos)
		{
			this.RemoveAt(pos);
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x00015B08 File Offset: 0x00013D08
		IEnumerator IEnumerable.GetEnumerator()
		{
			return (IEnumerator)this.GetEnumerator();
		}

		// Token: 0x04000236 RID: 566
		private const int DEFAULT_CAPACITY = 16;

		// Token: 0x04000237 RID: 567
		private IPlugin[] m_array;

		// Token: 0x04000238 RID: 568
		private int m_count = 0;

		// Token: 0x04000239 RID: 569
		private int m_version = 0;

		// Token: 0x020000BA RID: 186
		public interface IPluginCollectionEnumerator
		{
			// Token: 0x17000124 RID: 292
			// (get) Token: 0x06000551 RID: 1361
			IPlugin Current { get; }

			// Token: 0x06000552 RID: 1362
			bool MoveNext();

			// Token: 0x06000553 RID: 1363
			void Reset();
		}

		// Token: 0x020000BB RID: 187
		protected internal enum Tag
		{
			// Token: 0x0400023B RID: 571
			Default
		}

		// Token: 0x020000BC RID: 188
		private sealed class Enumerator : IEnumerator, PluginCollection.IPluginCollectionEnumerator
		{
			// Token: 0x06000554 RID: 1364 RVA: 0x00015B25 File Offset: 0x00013D25
			internal Enumerator(PluginCollection tc)
			{
				this.m_collection = tc;
				this.m_index = -1;
				this.m_version = tc.m_version;
			}

			// Token: 0x17000125 RID: 293
			// (get) Token: 0x06000555 RID: 1365 RVA: 0x00015B4C File Offset: 0x00013D4C
			public IPlugin Current
			{
				get
				{
					return this.m_collection[this.m_index];
				}
			}

			// Token: 0x06000556 RID: 1366 RVA: 0x00015B70 File Offset: 0x00013D70
			public bool MoveNext()
			{
				if (this.m_version != this.m_collection.m_version)
				{
					throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
				}
				this.m_index++;
				return this.m_index < this.m_collection.Count;
			}

			// Token: 0x06000557 RID: 1367 RVA: 0x00015BC6 File Offset: 0x00013DC6
			public void Reset()
			{
				this.m_index = -1;
			}

			// Token: 0x17000126 RID: 294
			// (get) Token: 0x06000558 RID: 1368 RVA: 0x00015BD0 File Offset: 0x00013DD0
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x0400023C RID: 572
			private readonly PluginCollection m_collection;

			// Token: 0x0400023D RID: 573
			private int m_index;

			// Token: 0x0400023E RID: 574
			private int m_version;
		}

		// Token: 0x020000BD RID: 189
		private sealed class ReadOnlyPluginCollection : PluginCollection
		{
			// Token: 0x06000559 RID: 1369 RVA: 0x00015BE8 File Offset: 0x00013DE8
			internal ReadOnlyPluginCollection(PluginCollection list) : base(PluginCollection.Tag.Default)
			{
				this.m_collection = list;
			}

			// Token: 0x0600055A RID: 1370 RVA: 0x00015BFB File Offset: 0x00013DFB
			public override void CopyTo(IPlugin[] array)
			{
				this.m_collection.CopyTo(array);
			}

			// Token: 0x0600055B RID: 1371 RVA: 0x00015C0B File Offset: 0x00013E0B
			public override void CopyTo(IPlugin[] array, int start)
			{
				this.m_collection.CopyTo(array, start);
			}

			// Token: 0x17000127 RID: 295
			// (get) Token: 0x0600055C RID: 1372 RVA: 0x00015C1C File Offset: 0x00013E1C
			public override int Count
			{
				get
				{
					return this.m_collection.Count;
				}
			}

			// Token: 0x17000128 RID: 296
			// (get) Token: 0x0600055D RID: 1373 RVA: 0x00015C3C File Offset: 0x00013E3C
			public override bool IsSynchronized
			{
				get
				{
					return this.m_collection.IsSynchronized;
				}
			}

			// Token: 0x17000129 RID: 297
			// (get) Token: 0x0600055E RID: 1374 RVA: 0x00015C5C File Offset: 0x00013E5C
			public override object SyncRoot
			{
				get
				{
					return this.m_collection.SyncRoot;
				}
			}

			// Token: 0x1700012A RID: 298
			public override IPlugin this[int i]
			{
				get
				{
					return this.m_collection[i];
				}
				set
				{
					throw new NotSupportedException("This is a Read Only Collection and can not be modified");
				}
			}

			// Token: 0x06000561 RID: 1377 RVA: 0x00015CA7 File Offset: 0x00013EA7
			public override int Add(IPlugin x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x06000562 RID: 1378 RVA: 0x00015CB4 File Offset: 0x00013EB4
			public override void Clear()
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x06000563 RID: 1379 RVA: 0x00015CC4 File Offset: 0x00013EC4
			public override bool Contains(IPlugin x)
			{
				return this.m_collection.Contains(x);
			}

			// Token: 0x06000564 RID: 1380 RVA: 0x00015CE4 File Offset: 0x00013EE4
			public override int IndexOf(IPlugin x)
			{
				return this.m_collection.IndexOf(x);
			}

			// Token: 0x06000565 RID: 1381 RVA: 0x00015D02 File Offset: 0x00013F02
			public override void Insert(int pos, IPlugin x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x06000566 RID: 1382 RVA: 0x00015D0F File Offset: 0x00013F0F
			public override void Remove(IPlugin x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x06000567 RID: 1383 RVA: 0x00015D1C File Offset: 0x00013F1C
			public override void RemoveAt(int pos)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x1700012B RID: 299
			// (get) Token: 0x06000568 RID: 1384 RVA: 0x00015D2C File Offset: 0x00013F2C
			public override bool IsFixedSize
			{
				get
				{
					return true;
				}
			}

			// Token: 0x1700012C RID: 300
			// (get) Token: 0x06000569 RID: 1385 RVA: 0x00015D40 File Offset: 0x00013F40
			public override bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x0600056A RID: 1386 RVA: 0x00015D54 File Offset: 0x00013F54
			public override PluginCollection.IPluginCollectionEnumerator GetEnumerator()
			{
				return this.m_collection.GetEnumerator();
			}

			// Token: 0x1700012D RID: 301
			// (get) Token: 0x0600056B RID: 1387 RVA: 0x00015D74 File Offset: 0x00013F74
			// (set) Token: 0x0600056C RID: 1388 RVA: 0x00015D91 File Offset: 0x00013F91
			public override int Capacity
			{
				get
				{
					return this.m_collection.Capacity;
				}
				set
				{
					throw new NotSupportedException("This is a Read Only Collection and can not be modified");
				}
			}

			// Token: 0x0600056D RID: 1389 RVA: 0x00015D9E File Offset: 0x00013F9E
			public override int AddRange(PluginCollection x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x0600056E RID: 1390 RVA: 0x00015DAB File Offset: 0x00013FAB
			public override int AddRange(IPlugin[] x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x0400023F RID: 575
			private readonly PluginCollection m_collection;
		}
	}
}
