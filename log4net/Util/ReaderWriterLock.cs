using System;
using System.Threading;

namespace log4net.Util
{
	// Token: 0x0200010D RID: 269
	public sealed class ReaderWriterLock
	{
		// Token: 0x060007D6 RID: 2006 RVA: 0x0001F2A6 File Offset: 0x0001D4A6
		public ReaderWriterLock()
		{
			this.m_lock = new ReaderWriterLockSlim();
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x0001F2BC File Offset: 0x0001D4BC
		public void AcquireReaderLock()
		{
			this.m_lock.EnterReadLock();
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x0001F2CB File Offset: 0x0001D4CB
		public void ReleaseReaderLock()
		{
			this.m_lock.ExitReadLock();
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x0001F2DA File Offset: 0x0001D4DA
		public void AcquireWriterLock()
		{
			this.m_lock.EnterWriteLock();
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x0001F2E9 File Offset: 0x0001D4E9
		public void ReleaseWriterLock()
		{
			this.m_lock.ExitWriteLock();
		}

		// Token: 0x040002E2 RID: 738
		private ReaderWriterLockSlim m_lock;
	}
}
