using System;
using System.Collections;
using System.IO;
using log4net.Util;

namespace log4net.ObjectRenderer
{
	// Token: 0x020000B6 RID: 182
	public sealed class DefaultRenderer : IObjectRenderer
	{
		// Token: 0x06000514 RID: 1300 RVA: 0x00014C08 File Offset: 0x00012E08
		public void RenderObject(RendererMap rendererMap, object obj, TextWriter writer)
		{
			if (rendererMap == null)
			{
				throw new ArgumentNullException("rendererMap");
			}
			if (obj == null)
			{
				writer.Write(SystemInfo.NullText);
			}
			else
			{
				Array array = obj as Array;
				if (array != null)
				{
					this.RenderArray(rendererMap, array, writer);
				}
				else
				{
					IEnumerable enumerable = obj as IEnumerable;
					if (enumerable != null)
					{
						ICollection collection = obj as ICollection;
						if (collection != null && collection.Count == 0)
						{
							writer.Write("{}");
						}
						else
						{
							IDictionary dictionary = obj as IDictionary;
							if (dictionary != null)
							{
								this.RenderEnumerator(rendererMap, dictionary.GetEnumerator(), writer);
							}
							else
							{
								this.RenderEnumerator(rendererMap, enumerable.GetEnumerator(), writer);
							}
						}
					}
					else
					{
						IEnumerator enumerator = obj as IEnumerator;
						if (enumerator != null)
						{
							this.RenderEnumerator(rendererMap, enumerator, writer);
						}
						else if (obj is DictionaryEntry)
						{
							this.RenderDictionaryEntry(rendererMap, (DictionaryEntry)obj, writer);
						}
						else
						{
							string text = obj.ToString();
							writer.Write((text == null) ? SystemInfo.NullText : text);
						}
					}
				}
			}
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00014D48 File Offset: 0x00012F48
		private void RenderArray(RendererMap rendererMap, Array array, TextWriter writer)
		{
			if (array.Rank != 1)
			{
				writer.Write(array.ToString());
			}
			else
			{
				writer.Write(array.GetType().Name + " {");
				int length = array.Length;
				if (length > 0)
				{
					rendererMap.FindAndRender(array.GetValue(0), writer);
					for (int i = 1; i < length; i++)
					{
						writer.Write(", ");
						rendererMap.FindAndRender(array.GetValue(i), writer);
					}
				}
				writer.Write("}");
			}
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00014DF0 File Offset: 0x00012FF0
		private void RenderEnumerator(RendererMap rendererMap, IEnumerator enumerator, TextWriter writer)
		{
			writer.Write("{");
			if (enumerator != null && enumerator.MoveNext())
			{
				rendererMap.FindAndRender(enumerator.Current, writer);
				while (enumerator.MoveNext())
				{
					writer.Write(", ");
					rendererMap.FindAndRender(enumerator.Current, writer);
				}
			}
			writer.Write("}");
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x00014E61 File Offset: 0x00013061
		private void RenderDictionaryEntry(RendererMap rendererMap, DictionaryEntry entry, TextWriter writer)
		{
			rendererMap.FindAndRender(entry.Key, writer);
			writer.Write("=");
			rendererMap.FindAndRender(entry.Value, writer);
		}
	}
}
