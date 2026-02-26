using System;
using System.Web.UI.WebControls;

namespace YuYue.Common
{
	// Token: 0x02000003 RID: 3
	public class CodeTable
	{
		// Token: 0x06000008 RID: 8 RVA: 0x0000210B File Offset: 0x0000030B
		public static void BindDropDownList(DropDownList ddlObject, Type obj)
		{
			ddlObject.DataSource = EnumDescription.GetFieldTexts(obj);
			ddlObject.DataValueField = "EnumValue";
			ddlObject.DataTextField = "EnumDisplayText";
			ddlObject.DataBind();
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002135 File Offset: 0x00000335
		public static void BindDropDownListFieldName(DropDownList ddlObject, Type obj)
		{
			ddlObject.DataSource = EnumDescription.GetFieldTexts(obj);
			ddlObject.DataValueField = "FieldName";
			ddlObject.DataTextField = "EnumDisplayText";
			ddlObject.DataBind();
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002160 File Offset: 0x00000360
		public static string GetDirectoryTemp(int columnId, string userName)
		{
			return string.Format(string.Format("/temp/{0}/{1}/{2}/{3}/", new object[]
			{
				columnId,
				userName,
				DateTime.Now.ToString("yyyy"),
				DateTime.Now.ToString("MM")
			}), Array.Empty<object>());
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000021C0 File Offset: 0x000003C0
		public static string GetDirectory(int columnId, string userName)
		{
			return string.Format(string.Format("{0}{1}/{2}/{3}/{4}/", new object[]
			{
				ConfigHelper.GetConfigString("FileFolder"),
				columnId,
				userName,
				DateTime.Now.ToString("yyyy"),
				DateTime.Now.ToString("MM")
			}), Array.Empty<object>());
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000222B File Offset: 0x0000042B
		public static void BindRadioButtonList(RadioButtonList radioListObject, Type obj)
		{
			radioListObject.DataSource = EnumDescription.GetFieldTexts(obj);
			radioListObject.DataValueField = "EnumValue";
			radioListObject.DataTextField = "EnumDisplayText";
			radioListObject.DataBind();
		}

		// Token: 0x04000001 RID: 1
		public const string EncryptKeyNormal = "xueyun";

		// Token: 0x04000002 RID: 2
		public const string EncryptKeyNormal2 = "ganxueyun";

		// Token: 0x04000003 RID: 3
		public const string EncryptKeyPwd = "Xue@Yun#888~";

		// Token: 0x04000004 RID: 4
		public const string EncryptKeySys = "Xue@Yun%66";

		// Token: 0x0200002C RID: 44
		public class SysConst
		{
			// Token: 0x04000071 RID: 113
			public const string AdminName = "xyadmin";

			// Token: 0x04000072 RID: 114
			public const string code_img = "code_img";

			// Token: 0x04000073 RID: 115
			public const string code_sms = "code_sms";

			// Token: 0x04000074 RID: 116
			public const string code_email = "code_email";

			// Token: 0x04000075 RID: 117
			public const string cache_config = "cache_config";

			// Token: 0x04000076 RID: 118
			public const string cache_user = "cache_user";
		}

		// Token: 0x0200002D RID: 45
		public class SysEmail
		{
			// Token: 0x04000077 RID: 119
			public const string displayName = "学云课后服务";

			// Token: 0x04000078 RID: 120
			public const string Account = "service@jxncxy.com";

			// Token: 0x04000079 RID: 121
			public const string pwd = "Abwgowcpqzcqechj1";

			// Token: 0x0400007A RID: 122
			public const string smtpServer = "smtp.exmail.qq.com";

			// Token: 0x0400007B RID: 123
			public const int smtpPort = 587;

			// Token: 0x0400007C RID: 124
			public const string popServer = "pop.exmail.qq.com";

			// Token: 0x0400007D RID: 125
			public const int popPort = 995;
		}

		// Token: 0x0200002E RID: 46
		public enum FileType
		{
			// Token: 0x0400007F RID: 127
			[EnumDescription("images")]
			images = 1,
			// Token: 0x04000080 RID: 128
			[EnumDescription("flashs")]
			flashs,
			// Token: 0x04000081 RID: 129
			[EnumDescription("files")]
			files,
			// Token: 0x04000082 RID: 130
			[EnumDescription("videos")]
			videos,
			// Token: 0x04000083 RID: 131
			[EnumDescription("audios")]
			audios,
			// Token: 0x04000084 RID: 132
			[EnumDescription("others")]
			others
		}

		// Token: 0x0200002F RID: 47
		public enum ActionType
		{
			// Token: 0x04000086 RID: 134
			[EnumDescription("增加")]
			Add = 1,
			// Token: 0x04000087 RID: 135
			[EnumDescription("编辑")]
			Edit,
			// Token: 0x04000088 RID: 136
			[EnumDescription("查看")]
			View,
			// Token: 0x04000089 RID: 137
			[EnumDescription("删除")]
			Delete,
			// Token: 0x0400008A RID: 138
			[EnumDescription("审核")]
			Audit
		}

		// Token: 0x02000030 RID: 48
		public enum RoleLevel
		{
			// Token: 0x0400008C RID: 140
			[EnumDescription("超级管理组")]
			SuperAdmin = 1,
			// Token: 0x0400008D RID: 141
			[EnumDescription("系统管理组")]
			SystemAdmin = 3,
			// Token: 0x0400008E RID: 142
			[EnumDescription("普通用户组")]
			NormalUser = 7
		}

		// Token: 0x02000031 RID: 49
		public enum ModuleType
		{
			// Token: 0x04000090 RID: 144
			[EnumDescription("目录")]
			catalogue = 1,
			// Token: 0x04000091 RID: 145
			[EnumDescription("菜单")]
			menu
		}

		// Token: 0x02000032 RID: 50
		public enum ResultCode
		{
			// Token: 0x04000093 RID: 147
			[EnumDescription("成功")]
			Succeed = 200,
			// Token: 0x04000094 RID: 148
			[EnumDescription("失败")]
			Failed = 400,
			// Token: 0x04000095 RID: 149
			[EnumDescription("没有登录")]
			UnAuth,
			// Token: 0x04000096 RID: 150
			[EnumDescription("无权限")]
			Forbidden = 403,
			// Token: 0x04000097 RID: 151
			[EnumDescription("不存在")]
			NotFound,
			// Token: 0x04000098 RID: 152
			[EnumDescription("错误")]
			Error = 500
		}
	}
}
