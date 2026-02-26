using System;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x020000F4 RID: 244
	public class CyclicBuffer
	{
		// Token: 0x060006C5 RID: 1733 RVA: 0x0001B6E4 File Offset: 0x000198E4
		public CyclicBuffer(int maxSize)
		{
			if (maxSize < 1)
			{
				throw SystemInfo.CreateArgumentOutOfRangeException("maxSize", maxSize, "Parameter: maxSize, Value: [" + maxSize + "] out of range. Non zero positive integer required");
			}
			this.m_maxSize = maxSize;
			this.m_events = new LoggingEvent[maxSize];
			this.m_first = 0;
			this.m_last = 0;
			this.m_numElems = 0;
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x0001B754 File Offset: 0x00019954
		public LoggingEvent Append(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			LoggingEvent result;
			lock (this)
			{
				LoggingEvent loggingEvent2 = this.m_events[this.m_last];
				this.m_events[this.m_last] = loggingEvent;
				if (++this.m_last == this.m_maxSize)
				{
					this.m_last = 0;
				}
				if (this.m_numElems < this.m_maxSize)
				{
					this.m_numElems++;
				}
				else if (++this.m_first == this.m_maxSize)
				{
					this.m_first = 0;
				}
				if (this.m_numElems < this.m_maxSize)
				{
					result = null;
				}
				else
				{
					result = loggingEvent2;
				}
			}
			return result;
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x0001B864 File Offset: 0x00019A64
		public LoggingEvent PopOldest()
		{
			LoggingEvent result;
			lock (this)
			{
				LoggingEvent loggingEvent = null;
				if (this.m_numElems > 0)
				{
					this.m_numElems--;
					loggingEvent = this.m_events[this.m_first];
					this.m_events[this.m_first] = null;
					if (++this.m_first == this.m_maxSize)
					{
						this.m_first = 0;
					}
				}
				result = loggingEvent;
			}
			return result;
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x0001B918 File Offset: 0x00019B18
		public LoggingEvent[] PopAll()
		{
			LoggingEvent[] result;
			lock (this)
			{
				LoggingEvent[] array = new LoggingEvent[this.m_numElems];
				if (this.m_numElems > 0)
				{
					if (this.m_first < this.m_last)
					{
						Array.Copy(this.m_events, this.m_first, array, 0, this.m_numElems);
					}
					else
					{
						Array.Copy(this.m_events, this.m_first, array, 0, this.m_maxSize - this.m_first);
						Array.Copy(this.m_events, 0, array, this.m_maxSize - this.m_first, this.m_last);
					}
				}
				this.Clear();
				result = array;
			}
			return result;
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x0001B9FC File Offset: 0x00019BFC
		public void Clear()
		{
			lock (this)
			{
				Array.Clear(this.m_events, 0, this.m_events.Length);
				this.m_first = 0;
				this.m_last = 0;
				this.m_numElems = 0;
			}
		}

		// Token: 0x17000164 RID: 356
		public LoggingEvent this[int i]
		{
			get
			{
				LoggingEvent result;
				lock (this)
				{
					if (i < 0 || i >= this.m_numElems)
					{
						result = null;
					}
					else
					{
						result = this.m_events[(this.m_first + i) % this.m_maxSize];
					}
				}
				return result;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x0001BAD8 File Offset: 0x00019CD8
		public int MaxSize
		{
			get
			{
				int maxSize;
				lock (this)
				{
					maxSize = this.m_maxSize;
				}
				return maxSize;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x0001BB20 File Offset: 0x00019D20
		public int Length
		{
			get
			{
				int numElems;
				lock (this)
				{
					numElems = this.m_numElems;
				}
				return numElems;
			}
		}

		// Token: 0x040002A2 RID: 674
		private LoggingEvent[] m_events;

		// Token: 0x040002A3 RID: 675
		private int m_first;

		// Token: 0x040002A4 RID: 676
		private int m_last;

		// Token: 0x040002A5 RID: 677
		private int m_numElems;

		// Token: 0x040002A6 RID: 678
		private int m_maxSize;
	}
}
