using System;
using System.Reflection;
using log4net.Core;
using log4net.Repository;

namespace log4net
{
	// Token: 0x0200011D RID: 285
	public sealed class LogManager
	{
		// Token: 0x0600083A RID: 2106 RVA: 0x00020932 File Offset: 0x0001EB32
		private LogManager()
		{
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x00020940 File Offset: 0x0001EB40
		public static ILog Exists(string name)
		{
			return LogManager.Exists(Assembly.GetCallingAssembly(), name);
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x00020960 File Offset: 0x0001EB60
		public static ILog Exists(string repository, string name)
		{
			return LogManager.WrapLogger(LoggerManager.Exists(repository, name));
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00020980 File Offset: 0x0001EB80
		public static ILog Exists(Assembly repositoryAssembly, string name)
		{
			return LogManager.WrapLogger(LoggerManager.Exists(repositoryAssembly, name));
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x000209A0 File Offset: 0x0001EBA0
		public static ILog[] GetCurrentLoggers()
		{
			return LogManager.GetCurrentLoggers(Assembly.GetCallingAssembly());
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x000209BC File Offset: 0x0001EBBC
		public static ILog[] GetCurrentLoggers(string repository)
		{
			return LogManager.WrapLoggers(LoggerManager.GetCurrentLoggers(repository));
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x000209DC File Offset: 0x0001EBDC
		public static ILog[] GetCurrentLoggers(Assembly repositoryAssembly)
		{
			return LogManager.WrapLoggers(LoggerManager.GetCurrentLoggers(repositoryAssembly));
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x000209FC File Offset: 0x0001EBFC
		public static ILog GetLogger(string name)
		{
			return LogManager.GetLogger(Assembly.GetCallingAssembly(), name);
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x00020A1C File Offset: 0x0001EC1C
		public static ILog GetLogger(string repository, string name)
		{
			return LogManager.WrapLogger(LoggerManager.GetLogger(repository, name));
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x00020A3C File Offset: 0x0001EC3C
		public static ILog GetLogger(Assembly repositoryAssembly, string name)
		{
			return LogManager.WrapLogger(LoggerManager.GetLogger(repositoryAssembly, name));
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x00020A5C File Offset: 0x0001EC5C
		public static ILog GetLogger(Type type)
		{
			return LogManager.GetLogger(Assembly.GetCallingAssembly(), type.FullName);
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x00020A80 File Offset: 0x0001EC80
		public static ILog GetLogger(string repository, Type type)
		{
			return LogManager.WrapLogger(LoggerManager.GetLogger(repository, type));
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x00020AA0 File Offset: 0x0001ECA0
		public static ILog GetLogger(Assembly repositoryAssembly, Type type)
		{
			return LogManager.WrapLogger(LoggerManager.GetLogger(repositoryAssembly, type));
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x00020ABE File Offset: 0x0001ECBE
		public static void Shutdown()
		{
			LoggerManager.Shutdown();
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x00020AC7 File Offset: 0x0001ECC7
		public static void ShutdownRepository()
		{
			LogManager.ShutdownRepository(Assembly.GetCallingAssembly());
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x00020AD5 File Offset: 0x0001ECD5
		public static void ShutdownRepository(string repository)
		{
			LoggerManager.ShutdownRepository(repository);
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x00020ADF File Offset: 0x0001ECDF
		public static void ShutdownRepository(Assembly repositoryAssembly)
		{
			LoggerManager.ShutdownRepository(repositoryAssembly);
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x00020AE9 File Offset: 0x0001ECE9
		public static void ResetConfiguration()
		{
			LogManager.ResetConfiguration(Assembly.GetCallingAssembly());
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x00020AF7 File Offset: 0x0001ECF7
		public static void ResetConfiguration(string repository)
		{
			LoggerManager.ResetConfiguration(repository);
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x00020B01 File Offset: 0x0001ED01
		public static void ResetConfiguration(Assembly repositoryAssembly)
		{
			LoggerManager.ResetConfiguration(repositoryAssembly);
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x00020B0C File Offset: 0x0001ED0C
		[Obsolete("Use GetRepository instead of GetLoggerRepository")]
		public static ILoggerRepository GetLoggerRepository()
		{
			return LogManager.GetRepository(Assembly.GetCallingAssembly());
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x00020B28 File Offset: 0x0001ED28
		[Obsolete("Use GetRepository instead of GetLoggerRepository")]
		public static ILoggerRepository GetLoggerRepository(string repository)
		{
			return LogManager.GetRepository(repository);
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x00020B40 File Offset: 0x0001ED40
		[Obsolete("Use GetRepository instead of GetLoggerRepository")]
		public static ILoggerRepository GetLoggerRepository(Assembly repositoryAssembly)
		{
			return LogManager.GetRepository(repositoryAssembly);
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x00020B58 File Offset: 0x0001ED58
		public static ILoggerRepository GetRepository()
		{
			return LogManager.GetRepository(Assembly.GetCallingAssembly());
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x00020B74 File Offset: 0x0001ED74
		public static ILoggerRepository GetRepository(string repository)
		{
			return LoggerManager.GetRepository(repository);
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x00020B8C File Offset: 0x0001ED8C
		public static ILoggerRepository GetRepository(Assembly repositoryAssembly)
		{
			return LoggerManager.GetRepository(repositoryAssembly);
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x00020BA4 File Offset: 0x0001EDA4
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(Type repositoryType)
		{
			return LogManager.CreateRepository(Assembly.GetCallingAssembly(), repositoryType);
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x00020BC4 File Offset: 0x0001EDC4
		public static ILoggerRepository CreateRepository(Type repositoryType)
		{
			return LogManager.CreateRepository(Assembly.GetCallingAssembly(), repositoryType);
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00020BE4 File Offset: 0x0001EDE4
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(string repository)
		{
			return LoggerManager.CreateRepository(repository);
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x00020BFC File Offset: 0x0001EDFC
		public static ILoggerRepository CreateRepository(string repository)
		{
			return LoggerManager.CreateRepository(repository);
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x00020C14 File Offset: 0x0001EE14
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(string repository, Type repositoryType)
		{
			return LoggerManager.CreateRepository(repository, repositoryType);
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x00020C30 File Offset: 0x0001EE30
		public static ILoggerRepository CreateRepository(string repository, Type repositoryType)
		{
			return LoggerManager.CreateRepository(repository, repositoryType);
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x00020C4C File Offset: 0x0001EE4C
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(Assembly repositoryAssembly, Type repositoryType)
		{
			return LoggerManager.CreateRepository(repositoryAssembly, repositoryType);
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x00020C68 File Offset: 0x0001EE68
		public static ILoggerRepository CreateRepository(Assembly repositoryAssembly, Type repositoryType)
		{
			return LoggerManager.CreateRepository(repositoryAssembly, repositoryType);
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x00020C84 File Offset: 0x0001EE84
		public static ILoggerRepository[] GetAllRepositories()
		{
			return LoggerManager.GetAllRepositories();
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x00020C9C File Offset: 0x0001EE9C
		private static ILog WrapLogger(ILogger logger)
		{
			return (ILog)LogManager.s_wrapperMap.GetWrapper(logger);
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x00020CC0 File Offset: 0x0001EEC0
		private static ILog[] WrapLoggers(ILogger[] loggers)
		{
			ILog[] array = new ILog[loggers.Length];
			for (int i = 0; i < loggers.Length; i++)
			{
				array[i] = LogManager.WrapLogger(loggers[i]);
			}
			return array;
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x00020CFC File Offset: 0x0001EEFC
		private static ILoggerWrapper WrapperCreationHandler(ILogger logger)
		{
			return new LogImpl(logger);
		}

		// Token: 0x0400030C RID: 780
		private static readonly WrapperMap s_wrapperMap = new WrapperMap(new WrapperCreationHandler(LogManager.WrapperCreationHandler));
	}
}
