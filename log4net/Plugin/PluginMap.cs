using System;
using System.Collections;
using log4net.Repository;

namespace log4net.Plugin
{
	// Token: 0x020000BE RID: 190
	public sealed class PluginMap
	{
		// Token: 0x0600056F RID: 1391 RVA: 0x00015DB8 File Offset: 0x00013FB8
		public PluginMap(ILoggerRepository repository)
		{
			this.m_repository = repository;
		}

		// Token: 0x1700012E RID: 302
		public IPlugin this[string name]
		{
			get
			{
				if (name == null)
				{
					throw new ArgumentNullException("name");
				}
				IPlugin result;
				lock (this)
				{
					result = (IPlugin)this.m_mapName2Plugin[name];
				}
				return result;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x00015E44 File Offset: 0x00014044
		public PluginCollection AllPlugins
		{
			get
			{
				PluginCollection result;
				lock (this)
				{
					result = new PluginCollection(this.m_mapName2Plugin.Values);
				}
				return result;
			}
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00015E98 File Offset: 0x00014098
		public void Add(IPlugin plugin)
		{
			if (plugin == null)
			{
				throw new ArgumentNullException("plugin");
			}
			IPlugin plugin2 = null;
			lock (this)
			{
				plugin2 = (this.m_mapName2Plugin[plugin.Name] as IPlugin);
				this.m_mapName2Plugin[plugin.Name] = plugin;
			}
			if (plugin2 != null)
			{
				plugin2.Shutdown();
			}
			plugin.Attach(this.m_repository);
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x00015F3C File Offset: 0x0001413C
		public void Remove(IPlugin plugin)
		{
			if (plugin == null)
			{
				throw new ArgumentNullException("plugin");
			}
			lock (this)
			{
				this.m_mapName2Plugin.Remove(plugin.Name);
			}
		}

		// Token: 0x04000240 RID: 576
		private readonly Hashtable m_mapName2Plugin = new Hashtable();

		// Token: 0x04000241 RID: 577
		private readonly ILoggerRepository m_repository;
	}
}
