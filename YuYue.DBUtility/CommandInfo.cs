using System;
using System.Data.Common;
using System.Data.SqlClient;

namespace YuYue.DBUtility
{
	// Token: 0x02000003 RID: 3
	public class CommandInfo
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x06000002 RID: 2 RVA: 0x00002088 File Offset: 0x00000288
		private event EventHandler _solicitationEvent;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000003 RID: 3 RVA: 0x000020BD File Offset: 0x000002BD
		// (remove) Token: 0x06000004 RID: 4 RVA: 0x000020C6 File Offset: 0x000002C6
		public event EventHandler SolicitationEvent
		{
			add
			{
				this._solicitationEvent += value;
			}
			remove
			{
				this._solicitationEvent -= value;
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000020CF File Offset: 0x000002CF
		public void OnSolicitationEvent()
		{
			if (this._solicitationEvent != null)
			{
				this._solicitationEvent(this, new EventArgs());
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000020EA File Offset: 0x000002EA
		public CommandInfo()
		{
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000020F4 File Offset: 0x000002F4
		public CommandInfo(string sqlText, SqlParameter[] para)
		{
			this.CommandText = sqlText;
			this.Parameters = para;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002118 File Offset: 0x00000318
		public CommandInfo(string sqlText, SqlParameter[] para, EffentNextType type)
		{
			this.CommandText = sqlText;
			this.Parameters = para;
			this.EffentNextType = type;
		}

		// Token: 0x04000007 RID: 7
		public object ShareObject;

		// Token: 0x04000008 RID: 8
		public object OriginalData;

		// Token: 0x0400000A RID: 10
		public string CommandText;

		// Token: 0x0400000B RID: 11
		public DbParameter[] Parameters;

		// Token: 0x0400000C RID: 12
		public EffentNextType EffentNextType;
	}
}
