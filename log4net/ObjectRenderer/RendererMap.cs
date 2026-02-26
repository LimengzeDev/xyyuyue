using System;
using System.Collections;
using System.Globalization;
using System.IO;
using log4net.Util;

namespace log4net.ObjectRenderer
{
	// Token: 0x020000B7 RID: 183
	public class RendererMap
	{
		// Token: 0x06000518 RID: 1304 RVA: 0x00014E8E File Offset: 0x0001308E
		public RendererMap()
		{
			this.m_map = Hashtable.Synchronized(new Hashtable());
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x00014EB4 File Offset: 0x000130B4
		public string FindAndRender(object obj)
		{
			string text = obj as string;
			string result;
			if (text != null)
			{
				result = text;
			}
			else
			{
				StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				this.FindAndRender(obj, stringWriter);
				result = stringWriter.ToString();
			}
			return result;
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00014EF4 File Offset: 0x000130F4
		public void FindAndRender(object obj, TextWriter writer)
		{
			if (obj == null)
			{
				writer.Write(SystemInfo.NullText);
			}
			else
			{
				string text = obj as string;
				if (text != null)
				{
					writer.Write(text);
				}
				else
				{
					try
					{
						this.Get(obj.GetType()).RenderObject(this, obj, writer);
					}
					catch (Exception ex)
					{
						LogLog.Error(RendererMap.declaringType, "Exception while rendering object of type [" + obj.GetType().FullName + "]", ex);
						string str = "";
						if (obj != null && obj.GetType() != null)
						{
							str = obj.GetType().FullName;
						}
						writer.Write("<log4net.Error>Exception rendering object type [" + str + "]");
						if (ex != null)
						{
							string str2 = null;
							try
							{
								str2 = ex.ToString();
							}
							catch
							{
							}
							writer.Write("<stackTrace>" + str2 + "</stackTrace>");
						}
						writer.Write("</log4net.Error>");
					}
				}
			}
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00015034 File Offset: 0x00013234
		public IObjectRenderer Get(object obj)
		{
			IObjectRenderer result;
			if (obj == null)
			{
				result = null;
			}
			else
			{
				result = this.Get(obj.GetType());
			}
			return result;
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00015064 File Offset: 0x00013264
		public IObjectRenderer Get(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			IObjectRenderer objectRenderer = (IObjectRenderer)this.m_cache[type];
			if (objectRenderer == null)
			{
				Type type2 = type;
				while (type2 != null)
				{
					objectRenderer = this.SearchTypeAndInterfaces(type2);
					if (objectRenderer != null)
					{
						break;
					}
					type2 = type2.BaseType;
				}
				if (objectRenderer == null)
				{
					objectRenderer = RendererMap.s_defaultRenderer;
				}
				this.m_cache[type] = objectRenderer;
			}
			return objectRenderer;
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00015100 File Offset: 0x00013300
		private IObjectRenderer SearchTypeAndInterfaces(Type type)
		{
			IObjectRenderer objectRenderer = (IObjectRenderer)this.m_map[type];
			IObjectRenderer result;
			if (objectRenderer != null)
			{
				result = objectRenderer;
			}
			else
			{
				foreach (Type type2 in type.GetInterfaces())
				{
					objectRenderer = this.SearchTypeAndInterfaces(type2);
					if (objectRenderer != null)
					{
						return objectRenderer;
					}
				}
				result = null;
			}
			return result;
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x00015174 File Offset: 0x00013374
		public IObjectRenderer DefaultRenderer
		{
			get
			{
				return RendererMap.s_defaultRenderer;
			}
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0001518B File Offset: 0x0001338B
		public void Clear()
		{
			this.m_map.Clear();
			this.m_cache.Clear();
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x000151A8 File Offset: 0x000133A8
		public void Put(Type typeToRender, IObjectRenderer renderer)
		{
			this.m_cache.Clear();
			if (typeToRender == null)
			{
				throw new ArgumentNullException("typeToRender");
			}
			if (renderer == null)
			{
				throw new ArgumentNullException("renderer");
			}
			this.m_map[typeToRender] = renderer;
		}

		// Token: 0x04000232 RID: 562
		private static readonly Type declaringType = typeof(RendererMap);

		// Token: 0x04000233 RID: 563
		private Hashtable m_map;

		// Token: 0x04000234 RID: 564
		private Hashtable m_cache = new Hashtable();

		// Token: 0x04000235 RID: 565
		private static IObjectRenderer s_defaultRenderer = new DefaultRenderer();
	}
}
