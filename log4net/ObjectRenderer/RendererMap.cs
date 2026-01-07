using System;
using System.Collections;
using System.Globalization;
using System.IO;
using log4net.Util;

namespace log4net.ObjectRenderer
{
	// Token: 0x020000AC RID: 172
	public class RendererMap
	{
		// Token: 0x060004A2 RID: 1186 RVA: 0x0000F21C File Offset: 0x0000E21C
		public RendererMap()
		{
			this.m_map = Hashtable.Synchronized(new Hashtable());
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0000F240 File Offset: 0x0000E240
		public string FindAndRender(object obj)
		{
			string text = obj as string;
			if (text != null)
			{
				return text;
			}
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			this.FindAndRender(obj, stringWriter);
			return stringWriter.ToString();
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0000F274 File Offset: 0x0000E274
		public void FindAndRender(object obj, TextWriter writer)
		{
			if (obj == null)
			{
				writer.Write(SystemInfo.NullText);
				return;
			}
			string text = obj as string;
			if (text != null)
			{
				writer.Write(text);
				return;
			}
			try
			{
				this.Get(obj.GetType()).RenderObject(this, obj, writer);
			}
			catch (Exception ex)
			{
				LogLog.Error("RendererMap: Exception while rendering object of type [" + obj.GetType().FullName + "]", ex);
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

		// Token: 0x060004A5 RID: 1189 RVA: 0x0000F360 File Offset: 0x0000E360
		public IObjectRenderer Get(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			return this.Get(obj.GetType());
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x0000F374 File Offset: 0x0000E374
		public IObjectRenderer Get(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			IObjectRenderer objectRenderer = (IObjectRenderer)this.m_cache[type];
			if (objectRenderer == null)
			{
				for (Type type2 = type; type2 != null; type2 = type2.BaseType)
				{
					objectRenderer = this.SearchTypeAndInterfaces(type2);
					if (objectRenderer != null)
					{
						break;
					}
				}
				if (objectRenderer == null)
				{
					objectRenderer = RendererMap.s_defaultRenderer;
				}
				this.m_cache[type] = objectRenderer;
			}
			return objectRenderer;
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0000F3D8 File Offset: 0x0000E3D8
		private IObjectRenderer SearchTypeAndInterfaces(Type type)
		{
			IObjectRenderer objectRenderer = (IObjectRenderer)this.m_map[type];
			if (objectRenderer != null)
			{
				return objectRenderer;
			}
			foreach (Type type2 in type.GetInterfaces())
			{
				objectRenderer = this.SearchTypeAndInterfaces(type2);
				if (objectRenderer != null)
				{
					return objectRenderer;
				}
			}
			return null;
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x0000F42C File Offset: 0x0000E42C
		public IObjectRenderer DefaultRenderer
		{
			get
			{
				return RendererMap.s_defaultRenderer;
			}
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0000F433 File Offset: 0x0000E433
		public void Clear()
		{
			this.m_map.Clear();
			this.m_cache.Clear();
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0000F44B File Offset: 0x0000E44B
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

		// Token: 0x040001CF RID: 463
		private Hashtable m_map;

		// Token: 0x040001D0 RID: 464
		private Hashtable m_cache = new Hashtable();

		// Token: 0x040001D1 RID: 465
		private static IObjectRenderer s_defaultRenderer = new DefaultRenderer();
	}
}
