using System;
using System.Runtime.InteropServices;
using System.Text;

namespace YuYue.Common
{
	// Token: 0x02000013 RID: 19
	public class IniFile
	{
		// Token: 0x0600009C RID: 156 RVA: 0x00005E0A File Offset: 0x0000400A
		public IniFile(string INIPath)
		{
			this.path = INIPath;
		}

		// Token: 0x0600009D RID: 157
		[DllImport("kernel32")]
		private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

		// Token: 0x0600009E RID: 158
		[DllImport("kernel32")]
		private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

		// Token: 0x0600009F RID: 159
		[DllImport("kernel32")]
		private static extern int GetPrivateProfileString(string section, string key, string defVal, byte[] retVal, int size, string filePath);

		// Token: 0x060000A0 RID: 160 RVA: 0x00005E19 File Offset: 0x00004019
		public void IniWriteValue(string Section, string Key, string Value)
		{
			IniFile.WritePrivateProfileString(Section, Key, Value, this.path);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00005E2C File Offset: 0x0000402C
		public string IniReadValue(string Section, string Key)
		{
			StringBuilder temp = new StringBuilder(255);
			IniFile.GetPrivateProfileString(Section, Key, "", temp, 255, this.path);
			return temp.ToString();
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00005E64 File Offset: 0x00004064
		public byte[] IniReadValues(string section, string key)
		{
			byte[] temp = new byte[255];
			IniFile.GetPrivateProfileString(section, key, "", temp, 255, this.path);
			return temp;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00005E96 File Offset: 0x00004096
		public void ClearAllSection()
		{
			this.IniWriteValue(null, null, null);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00005EA1 File Offset: 0x000040A1
		public void ClearSection(string Section)
		{
			this.IniWriteValue(Section, null, null);
		}

		// Token: 0x04000055 RID: 85
		public string path;
	}
}
