using System;

namespace log4net.Util
{
	// Token: 0x02000115 RID: 277
	public sealed class ThreadContextStacks
	{
		// Token: 0x06000818 RID: 2072 RVA: 0x00020284 File Offset: 0x0001E484
		internal ThreadContextStacks(ContextPropertiesBase properties)
		{
			this.m_properties = properties;
		}

		// Token: 0x170001B9 RID: 441
		public ThreadContextStack this[string key]
		{
			get
			{
				object obj = this.m_properties[key];
				ThreadContextStack threadContextStack;
				if (obj == null)
				{
					threadContextStack = new ThreadContextStack();
					this.m_properties[key] = threadContextStack;
				}
				else
				{
					threadContextStack = (obj as ThreadContextStack);
					if (threadContextStack == null)
					{
						string text = SystemInfo.NullText;
						try
						{
							text = obj.ToString();
						}
						catch
						{
						}
						LogLog.Error(ThreadContextStacks.declaringType, string.Concat(new string[]
						{
							"ThreadContextStacks: Request for stack named [",
							key,
							"] failed because a property with the same name exists which is a [",
							obj.GetType().Name,
							"] with value [",
							text,
							"]"
						}));
						threadContextStack = new ThreadContextStack();
					}
				}
				return threadContextStack;
			}
		}

		// Token: 0x040002F7 RID: 759
		private readonly ContextPropertiesBase m_properties;

		// Token: 0x040002F8 RID: 760
		private static readonly Type declaringType = typeof(ThreadContextStacks);
	}
}
