using System;
using System.Runtime.Remoting;
using System.Security;
using log4net.Appender;
using log4net.Core;
using log4net.Repository;
using log4net.Util;

namespace log4net.Plugin
{
	// Token: 0x020000C0 RID: 192
	public class RemoteLoggingServerPlugin : PluginSkeleton
	{
		// Token: 0x0600057B RID: 1403 RVA: 0x0001600E File Offset: 0x0001420E
		public RemoteLoggingServerPlugin() : base("RemoteLoggingServerPlugin:Unset URI")
		{
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0001601E File Offset: 0x0001421E
		public RemoteLoggingServerPlugin(string sinkUri) : base("RemoteLoggingServerPlugin:" + sinkUri)
		{
			this.m_sinkUri = sinkUri;
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x0001603C File Offset: 0x0001423C
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x00016054 File Offset: 0x00014254
		public virtual string SinkUri
		{
			get
			{
				return this.m_sinkUri;
			}
			set
			{
				this.m_sinkUri = value;
			}
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x00016060 File Offset: 0x00014260
		[SecuritySafeCritical]
		public override void Attach(ILoggerRepository repository)
		{
			base.Attach(repository);
			this.m_sink = new RemoteLoggingServerPlugin.RemoteLoggingSinkImpl(repository);
			try
			{
				RemotingServices.Marshal(this.m_sink, this.m_sinkUri, typeof(RemotingAppender.IRemoteLoggingSink));
			}
			catch (Exception exception)
			{
				LogLog.Error(RemoteLoggingServerPlugin.declaringType, "Failed to Marshal remoting sink", exception);
			}
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x000160CC File Offset: 0x000142CC
		[SecuritySafeCritical]
		public override void Shutdown()
		{
			RemotingServices.Disconnect(this.m_sink);
			this.m_sink = null;
			base.Shutdown();
		}

		// Token: 0x04000244 RID: 580
		private RemoteLoggingServerPlugin.RemoteLoggingSinkImpl m_sink;

		// Token: 0x04000245 RID: 581
		private string m_sinkUri;

		// Token: 0x04000246 RID: 582
		private static readonly Type declaringType = typeof(RemoteLoggingServerPlugin);

		// Token: 0x020000C1 RID: 193
		private class RemoteLoggingSinkImpl : MarshalByRefObject, RemotingAppender.IRemoteLoggingSink
		{
			// Token: 0x06000582 RID: 1410 RVA: 0x000160FA File Offset: 0x000142FA
			public RemoteLoggingSinkImpl(ILoggerRepository repository)
			{
				this.m_repository = repository;
			}

			// Token: 0x06000583 RID: 1411 RVA: 0x0001610C File Offset: 0x0001430C
			public void LogEvents(LoggingEvent[] events)
			{
				if (events != null)
				{
					foreach (LoggingEvent loggingEvent in events)
					{
						if (loggingEvent != null)
						{
							this.m_repository.Log(loggingEvent);
						}
					}
				}
			}

			// Token: 0x06000584 RID: 1412 RVA: 0x00016158 File Offset: 0x00014358
			[SecurityCritical]
			public override object InitializeLifetimeService()
			{
				return null;
			}

			// Token: 0x04000247 RID: 583
			private readonly ILoggerRepository m_repository;
		}
	}
}
