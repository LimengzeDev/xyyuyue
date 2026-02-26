using System;
using System.Collections;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Security;
using System.Threading;

namespace log4net.Util
{
	// Token: 0x0200010F RID: 271
	public sealed class SystemInfo
	{
		// Token: 0x060007DE RID: 2014 RVA: 0x0001F33F File Offset: 0x0001D53F
		private SystemInfo()
		{
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x0001F34C File Offset: 0x0001D54C
		static SystemInfo()
		{
			string text = "(null)";
			string text2 = "NOT AVAILABLE";
			string appSetting = SystemInfo.GetAppSetting("log4net.NullText");
			if (appSetting != null && appSetting.Length > 0)
			{
				LogLog.Debug(SystemInfo.declaringType, "Initializing NullText value to [" + appSetting + "].");
				text = appSetting;
			}
			string appSetting2 = SystemInfo.GetAppSetting("log4net.NotAvailableText");
			if (appSetting2 != null && appSetting2.Length > 0)
			{
				LogLog.Debug(SystemInfo.declaringType, "Initializing NotAvailableText value to [" + appSetting2 + "].");
				text2 = appSetting2;
			}
			SystemInfo.s_notAvailableText = text2;
			SystemInfo.s_nullText = text;
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060007E0 RID: 2016 RVA: 0x0001F41C File Offset: 0x0001D61C
		public static string NewLine
		{
			get
			{
				return Environment.NewLine;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060007E1 RID: 2017 RVA: 0x0001F434 File Offset: 0x0001D634
		public static string ApplicationBaseDirectory
		{
			get
			{
				return AppDomain.CurrentDomain.BaseDirectory;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060007E2 RID: 2018 RVA: 0x0001F450 File Offset: 0x0001D650
		public static string ConfigurationFileLocation
		{
			get
			{
				return AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060007E3 RID: 2019 RVA: 0x0001F474 File Offset: 0x0001D674
		public static string EntryAssemblyLocation
		{
			get
			{
				return Assembly.GetEntryAssembly().Location;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060007E4 RID: 2020 RVA: 0x0001F490 File Offset: 0x0001D690
		public static int CurrentThreadId
		{
			get
			{
				return Thread.CurrentThread.ManagedThreadId;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060007E5 RID: 2021 RVA: 0x0001F4AC File Offset: 0x0001D6AC
		public static string HostName
		{
			get
			{
				if (SystemInfo.s_hostName == null)
				{
					try
					{
						SystemInfo.s_hostName = Dns.GetHostName();
					}
					catch (SocketException)
					{
						LogLog.Debug(SystemInfo.declaringType, "Socket exception occurred while getting the dns hostname. Error Ignored.");
					}
					catch (SecurityException)
					{
						LogLog.Debug(SystemInfo.declaringType, "Security exception occurred while getting the dns hostname. Error Ignored.");
					}
					catch (Exception exception)
					{
						LogLog.Debug(SystemInfo.declaringType, "Some other exception occurred while getting the dns hostname. Error Ignored.", exception);
					}
					if (SystemInfo.s_hostName == null || SystemInfo.s_hostName.Length == 0)
					{
						try
						{
							SystemInfo.s_hostName = Environment.MachineName;
						}
						catch (InvalidOperationException)
						{
						}
						catch (SecurityException)
						{
						}
					}
					if (SystemInfo.s_hostName == null || SystemInfo.s_hostName.Length == 0)
					{
						SystemInfo.s_hostName = SystemInfo.s_notAvailableText;
						LogLog.Debug(SystemInfo.declaringType, "Could not determine the hostname. Error Ignored. Empty host name will be used");
					}
				}
				return SystemInfo.s_hostName;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060007E6 RID: 2022 RVA: 0x0001F5DC File Offset: 0x0001D7DC
		public static string ApplicationFriendlyName
		{
			get
			{
				if (SystemInfo.s_appFriendlyName == null)
				{
					try
					{
						SystemInfo.s_appFriendlyName = AppDomain.CurrentDomain.FriendlyName;
					}
					catch (SecurityException)
					{
						LogLog.Debug(SystemInfo.declaringType, "Security exception while trying to get current domain friendly name. Error Ignored.");
					}
					if (SystemInfo.s_appFriendlyName == null || SystemInfo.s_appFriendlyName.Length == 0)
					{
						try
						{
							string entryAssemblyLocation = SystemInfo.EntryAssemblyLocation;
							SystemInfo.s_appFriendlyName = Path.GetFileName(entryAssemblyLocation);
						}
						catch (SecurityException)
						{
						}
					}
					if (SystemInfo.s_appFriendlyName == null || SystemInfo.s_appFriendlyName.Length == 0)
					{
						SystemInfo.s_appFriendlyName = SystemInfo.s_notAvailableText;
					}
				}
				return SystemInfo.s_appFriendlyName;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060007E7 RID: 2023 RVA: 0x0001F6B4 File Offset: 0x0001D8B4
		public static DateTime ProcessStartTime
		{
			get
			{
				return SystemInfo.s_processStartTime;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060007E8 RID: 2024 RVA: 0x0001F6CC File Offset: 0x0001D8CC
		// (set) Token: 0x060007E9 RID: 2025 RVA: 0x0001F6E3 File Offset: 0x0001D8E3
		public static string NullText
		{
			get
			{
				return SystemInfo.s_nullText;
			}
			set
			{
				SystemInfo.s_nullText = value;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060007EA RID: 2026 RVA: 0x0001F6EC File Offset: 0x0001D8EC
		// (set) Token: 0x060007EB RID: 2027 RVA: 0x0001F703 File Offset: 0x0001D903
		public static string NotAvailableText
		{
			get
			{
				return SystemInfo.s_notAvailableText;
			}
			set
			{
				SystemInfo.s_notAvailableText = value;
			}
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x0001F70C File Offset: 0x0001D90C
		public static string AssemblyLocationInfo(Assembly myAssembly)
		{
			string result;
			if (myAssembly.GlobalAssemblyCache)
			{
				result = "Global Assembly Cache";
			}
			else
			{
				try
				{
					if (myAssembly.IsDynamic)
					{
						result = "Dynamic Assembly";
					}
					else
					{
						result = myAssembly.Location;
					}
				}
				catch (NotSupportedException)
				{
					result = "Dynamic Assembly";
				}
				catch (TargetInvocationException ex)
				{
					result = "Location Detect Failed (" + ex.Message + ")";
				}
				catch (ArgumentException ex2)
				{
					result = "Location Detect Failed (" + ex2.Message + ")";
				}
				catch (SecurityException)
				{
					result = "Location Permission Denied";
				}
			}
			return result;
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x0001F7D0 File Offset: 0x0001D9D0
		public static string AssemblyQualifiedName(Type type)
		{
			return type.FullName + ", " + type.Assembly.FullName;
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x0001F800 File Offset: 0x0001DA00
		public static string AssemblyShortName(Assembly myAssembly)
		{
			string text = myAssembly.FullName;
			int num = text.IndexOf(',');
			if (num > 0)
			{
				text = text.Substring(0, num);
			}
			return text.Trim();
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x0001F840 File Offset: 0x0001DA40
		public static string AssemblyFileName(Assembly myAssembly)
		{
			return Path.GetFileName(myAssembly.Location);
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x0001F860 File Offset: 0x0001DA60
		public static Type GetTypeFromString(Type relativeType, string typeName, bool throwOnError, bool ignoreCase)
		{
			return SystemInfo.GetTypeFromString(relativeType.Assembly, typeName, throwOnError, ignoreCase);
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x0001F880 File Offset: 0x0001DA80
		public static Type GetTypeFromString(string typeName, bool throwOnError, bool ignoreCase)
		{
			return SystemInfo.GetTypeFromString(Assembly.GetCallingAssembly(), typeName, throwOnError, ignoreCase);
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x0001F8A0 File Offset: 0x0001DAA0
		public static Type GetTypeFromString(Assembly relativeAssembly, string typeName, bool throwOnError, bool ignoreCase)
		{
			Type result;
			if (typeName.IndexOf(',') == -1)
			{
				Type type = relativeAssembly.GetType(typeName, false, ignoreCase);
				if (type != null)
				{
					result = type;
				}
				else
				{
					Assembly[] array = null;
					try
					{
						array = AppDomain.CurrentDomain.GetAssemblies();
					}
					catch (SecurityException)
					{
					}
					if (array != null)
					{
						foreach (Assembly assembly in array)
						{
							type = assembly.GetType(typeName, false, ignoreCase);
							if (type != null)
							{
								LogLog.Debug(SystemInfo.declaringType, string.Concat(new string[]
								{
									"Loaded type [",
									typeName,
									"] from assembly [",
									assembly.FullName,
									"] by searching loaded assemblies."
								}));
								return type;
							}
						}
					}
					if (throwOnError)
					{
						throw new TypeLoadException(string.Concat(new string[]
						{
							"Could not load type [",
							typeName,
							"]. Tried assembly [",
							relativeAssembly.FullName,
							"] and all loaded assemblies"
						}));
					}
					result = null;
				}
			}
			else
			{
				result = Type.GetType(typeName, throwOnError, ignoreCase);
			}
			return result;
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x0001FA04 File Offset: 0x0001DC04
		public static Guid NewGuid()
		{
			return Guid.NewGuid();
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x0001FA1C File Offset: 0x0001DC1C
		public static ArgumentOutOfRangeException CreateArgumentOutOfRangeException(string parameterName, object actualValue, string message)
		{
			return new ArgumentOutOfRangeException(parameterName, actualValue, message);
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0001FA38 File Offset: 0x0001DC38
		public static bool TryParse(string s, out int val)
		{
			val = 0;
			try
			{
				double value;
				if (double.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
				{
					val = Convert.ToInt32(value);
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x0001FA8C File Offset: 0x0001DC8C
		public static bool TryParse(string s, out long val)
		{
			val = 0L;
			try
			{
				double value;
				if (double.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
				{
					val = Convert.ToInt64(value);
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x0001FAE0 File Offset: 0x0001DCE0
		public static bool TryParse(string s, out short val)
		{
			val = 0;
			try
			{
				double value;
				if (double.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
				{
					val = Convert.ToInt16(value);
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x0001FB34 File Offset: 0x0001DD34
		public static string GetAppSetting(string key)
		{
			try
			{
				return ConfigurationManager.AppSettings[key];
			}
			catch (Exception exception)
			{
				LogLog.Error(SystemInfo.declaringType, "Exception while reading ConfigurationSettings. Check your .config file is well formed XML.", exception);
			}
			return null;
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x0001FB80 File Offset: 0x0001DD80
		public static string ConvertToFullPath(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			string text = "";
			try
			{
				string applicationBaseDirectory = SystemInfo.ApplicationBaseDirectory;
				if (applicationBaseDirectory != null)
				{
					Uri uri = new Uri(applicationBaseDirectory);
					if (uri.IsFile)
					{
						text = uri.LocalPath;
					}
				}
			}
			catch
			{
			}
			string fullPath;
			if (text != null && text.Length > 0)
			{
				fullPath = Path.GetFullPath(Path.Combine(text, path));
			}
			else
			{
				fullPath = Path.GetFullPath(path);
			}
			return fullPath;
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x0001FC2C File Offset: 0x0001DE2C
		public static Hashtable CreateCaseInsensitiveHashtable()
		{
			return new Hashtable(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x040002E3 RID: 739
		private const string DEFAULT_NULL_TEXT = "(null)";

		// Token: 0x040002E4 RID: 740
		private const string DEFAULT_NOT_AVAILABLE_TEXT = "NOT AVAILABLE";

		// Token: 0x040002E5 RID: 741
		public static readonly Type[] EmptyTypes = new Type[0];

		// Token: 0x040002E6 RID: 742
		private static readonly Type declaringType = typeof(SystemInfo);

		// Token: 0x040002E7 RID: 743
		private static string s_hostName;

		// Token: 0x040002E8 RID: 744
		private static string s_appFriendlyName;

		// Token: 0x040002E9 RID: 745
		private static string s_nullText;

		// Token: 0x040002EA RID: 746
		private static string s_notAvailableText;

		// Token: 0x040002EB RID: 747
		private static DateTime s_processStartTime = DateTime.Now;
	}
}
