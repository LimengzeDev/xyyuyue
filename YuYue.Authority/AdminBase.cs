using System;
using System.Web.UI;
using YuYue.Common;
using YuYue.Common.DEncrypt;
using YuYue.Model;

namespace YuYue.Authority
{
	// Token: 0x02000002 RID: 2
	public class AdminBase : Page
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public int ColumnId
		{
			get
			{
				int _columnId;
				if (int.TryParse(DESEncrypt.Decrypt(Utils.CookieGet("auth_ColumnId")), out _columnId))
				{
					return _columnId;
				}
				throw new Exception("登录超时，请重新登录！");
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002081 File Offset: 0x00000281
		public string ColumnPath
		{
			get
			{
				if (Utils.CookieGet("auth_ColumnPath") != null)
				{
					return DESEncrypt.Decrypt(Utils.CookieGet("auth_ColumnPath"));
				}
				throw new Exception("登录超时，请重新登录！");
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000003 RID: 3 RVA: 0x000020A9 File Offset: 0x000002A9
		public bool IsAdmin
		{
			get
			{
				return this.UserInfo.UserName == "xyadmin";
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000004 RID: 4 RVA: 0x000020C0 File Offset: 0x000002C0
		public Guid UserId
		{
			get
			{
				Guid _UserId;
				if (Guid.TryParse(DESEncrypt.Decrypt(Utils.CookieGet("auth_UserId")), out _UserId))
				{
					return _UserId;
				}
				throw new Exception("登录超时，请重新登录！");
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000020F1 File Offset: 0x000002F1
		public string UserAuth
		{
			get
			{
				if (Utils.CookieGet("auth_AuthorityStr") != null)
				{
					return DESEncrypt.Decrypt(Utils.CookieGet("auth_AuthorityStr"));
				}
				throw new Exception("登录超时，请重新登录！");
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002119 File Offset: 0x00000319
		public string UserAuthM
		{
			get
			{
				if (Utils.CookieGet("auth_AuthorityMStr") != null)
				{
					return DESEncrypt.Decrypt(Utils.CookieGet("auth_AuthorityMStr"));
				}
				throw new Exception("登录超时，请重新登录！");
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002141 File Offset: 0x00000341
		public auth_userInfo UserInfo
		{
			get
			{
				if (Utils.CookieGet("auth_UserInfo") != null)
				{
					return JsonHelper.DeserializeObject<auth_userInfo>(DESEncrypt.Decrypt(Utils.CookieGet("auth_UserInfo")));
				}
				throw new Exception("登录超时，请重新登录！");
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000008 RID: 8 RVA: 0x0000216E File Offset: 0x0000036E
		public sys_config ConfigInfo
		{
			get
			{
				if (Utils.CookieGet("auth_ConfigInfo") != null)
				{
					return JsonHelper.DeserializeObject<sys_config>(DESEncrypt.Decrypt(Utils.CookieGet("auth_ConfigInfo")));
				}
				throw new Exception("登录超时，请重新登录！");
			}
		}
	}
}
