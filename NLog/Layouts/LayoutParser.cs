using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using NLog.Common;
using NLog.Conditions;
using NLog.Config;
using NLog.Internal;
using NLog.LayoutRenderers;
using NLog.LayoutRenderers.Wrappers;

namespace NLog.Layouts
{
	/// <summary>
	/// Parses layout strings.
	/// </summary>
	// Token: 0x020000DA RID: 218
	internal sealed class LayoutParser
	{
		// Token: 0x06000504 RID: 1284 RVA: 0x0000DBE4 File Offset: 0x0000BDE4
		internal static LayoutRenderer[] CompileLayout(ConfigurationItemFactory configurationItemFactory, SimpleStringReader sr, bool isNested, out string text)
		{
			List<LayoutRenderer> list = new List<LayoutRenderer>();
			StringBuilder stringBuilder = new StringBuilder();
			int position = sr.Position;
			int num;
			while ((num = sr.Peek()) != -1 && (!isNested || (num != 125 && num != 58)))
			{
				sr.Read();
				if (num == 36 && sr.Peek() == 123)
				{
					if (stringBuilder.Length > 0)
					{
						list.Add(new LiteralLayoutRenderer(stringBuilder.ToString()));
						stringBuilder.Length = 0;
					}
					LayoutRenderer layoutRenderer = LayoutParser.ParseLayoutRenderer(configurationItemFactory, sr);
					if (LayoutParser.CanBeConvertedToLiteral(layoutRenderer))
					{
						layoutRenderer = LayoutParser.ConvertToLiteral(layoutRenderer);
					}
					list.Add(layoutRenderer);
				}
				else
				{
					stringBuilder.Append((char)num);
				}
			}
			if (stringBuilder.Length > 0)
			{
				list.Add(new LiteralLayoutRenderer(stringBuilder.ToString()));
				stringBuilder.Length = 0;
			}
			int position2 = sr.Position;
			LayoutParser.MergeLiterals(list);
			text = sr.Substring(position, position2);
			return list.ToArray();
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0000DCC4 File Offset: 0x0000BEC4
		private static string ParseLayoutRendererName(SimpleStringReader sr)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num;
			while ((num = sr.Peek()) != -1 && num != 58 && num != 125)
			{
				stringBuilder.Append((char)num);
				sr.Read();
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0000DD04 File Offset: 0x0000BF04
		private static string ParseParameterName(SimpleStringReader sr)
		{
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			int num2;
			while ((num2 = sr.Peek()) != -1 && ((num2 != 61 && num2 != 125 && num2 != 58) || num != 0))
			{
				if (num2 == 36)
				{
					sr.Read();
					stringBuilder.Append('$');
					if (sr.Peek() == 123)
					{
						stringBuilder.Append('{');
						num++;
						sr.Read();
					}
				}
				else
				{
					if (num2 == 125)
					{
						num--;
					}
					if (num2 == 92)
					{
						sr.Read();
						stringBuilder.Append((char)sr.Read());
					}
					else
					{
						stringBuilder.Append((char)num2);
						sr.Read();
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0000DDAC File Offset: 0x0000BFAC
		private static string ParseParameterValue(SimpleStringReader sr)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num;
			while ((num = sr.Peek()) != -1 && num != 58 && num != 125)
			{
				if (num == 92)
				{
					sr.Read();
					stringBuilder.Append((char)sr.Read());
				}
				else
				{
					stringBuilder.Append((char)num);
					sr.Read();
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x0000DE08 File Offset: 0x0000C008
		private static LayoutRenderer ParseLayoutRenderer(ConfigurationItemFactory configurationItemFactory, SimpleStringReader sr)
		{
			int num = sr.Read();
			string itemName = LayoutParser.ParseLayoutRendererName(sr);
			LayoutRenderer layoutRenderer = configurationItemFactory.LayoutRenderers.CreateInstance(itemName);
			Dictionary<Type, LayoutRenderer> dictionary = new Dictionary<Type, LayoutRenderer>();
			List<LayoutRenderer> list = new List<LayoutRenderer>();
			num = sr.Read();
			while (num != -1 && num != 125)
			{
				string text = LayoutParser.ParseParameterName(sr).Trim();
				PropertyInfo propertyInfo2;
				if (sr.Peek() == 61)
				{
					sr.Read();
					LayoutRenderer layoutRenderer2 = layoutRenderer;
					PropertyInfo propertyInfo;
					Type key;
					if (!PropertyHelper.TryGetPropertyInfo(layoutRenderer, text, out propertyInfo) && configurationItemFactory.AmbientProperties.TryGetDefinition(text, out key))
					{
						LayoutRenderer layoutRenderer3;
						if (!dictionary.TryGetValue(key, out layoutRenderer3))
						{
							layoutRenderer3 = configurationItemFactory.AmbientProperties.CreateInstance(text);
							dictionary[key] = layoutRenderer3;
							list.Add(layoutRenderer3);
						}
						if (!PropertyHelper.TryGetPropertyInfo(layoutRenderer3, text, out propertyInfo))
						{
							propertyInfo = null;
						}
						else
						{
							layoutRenderer2 = layoutRenderer3;
						}
					}
					if (propertyInfo == null)
					{
						LayoutParser.ParseParameterValue(sr);
					}
					else if (typeof(Layout).IsAssignableFrom(propertyInfo.PropertyType))
					{
						SimpleLayout simpleLayout = new SimpleLayout();
						string text2;
						LayoutRenderer[] renderers = LayoutParser.CompileLayout(configurationItemFactory, sr, true, out text2);
						simpleLayout.SetRenderers(renderers, text2);
						propertyInfo.SetValue(layoutRenderer2, simpleLayout, null);
					}
					else if (typeof(ConditionExpression).IsAssignableFrom(propertyInfo.PropertyType))
					{
						ConditionExpression value = ConditionParser.ParseExpression(sr, configurationItemFactory);
						propertyInfo.SetValue(layoutRenderer2, value, null);
					}
					else
					{
						string value2 = LayoutParser.ParseParameterValue(sr);
						PropertyHelper.SetPropertyFromString(layoutRenderer2, text, value2, configurationItemFactory);
					}
				}
				else if (PropertyHelper.TryGetPropertyInfo(layoutRenderer, string.Empty, out propertyInfo2))
				{
					if (typeof(SimpleLayout) == propertyInfo2.PropertyType)
					{
						propertyInfo2.SetValue(layoutRenderer, new SimpleLayout(text), null);
					}
					else
					{
						string value3 = text;
						PropertyHelper.SetPropertyFromString(layoutRenderer, propertyInfo2.Name, value3, configurationItemFactory);
					}
				}
				else
				{
					InternalLogger.Warn("{0} has no default property", new object[]
					{
						layoutRenderer.GetType().FullName
					});
				}
				num = sr.Read();
			}
			return LayoutParser.ApplyWrappers(configurationItemFactory, layoutRenderer, list);
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x0000DFF8 File Offset: 0x0000C1F8
		private static LayoutRenderer ApplyWrappers(ConfigurationItemFactory configurationItemFactory, LayoutRenderer lr, List<LayoutRenderer> orderedWrappers)
		{
			for (int i = orderedWrappers.Count - 1; i >= 0; i--)
			{
				WrapperLayoutRendererBase wrapperLayoutRendererBase = (WrapperLayoutRendererBase)orderedWrappers[i];
				InternalLogger.Trace("Wrapping {0} with {1}", new object[]
				{
					lr.GetType().Name,
					wrapperLayoutRendererBase.GetType().Name
				});
				if (LayoutParser.CanBeConvertedToLiteral(lr))
				{
					lr = LayoutParser.ConvertToLiteral(lr);
				}
				wrapperLayoutRendererBase.Inner = new SimpleLayout(new LayoutRenderer[]
				{
					lr
				}, string.Empty, configurationItemFactory);
				lr = wrapperLayoutRendererBase;
			}
			return lr;
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0000E084 File Offset: 0x0000C284
		private static bool CanBeConvertedToLiteral(LayoutRenderer lr)
		{
			foreach (IRenderable renderable in ObjectGraphScanner.FindReachableObjects<IRenderable>(new object[]
			{
				lr
			}))
			{
				if (renderable.GetType() != typeof(SimpleLayout) && !renderable.GetType().IsDefined(typeof(AppDomainFixedOutputAttribute), false))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0000E0EC File Offset: 0x0000C2EC
		private static void MergeLiterals(List<LayoutRenderer> list)
		{
			int num = 0;
			while (num + 1 < list.Count)
			{
				LiteralLayoutRenderer literalLayoutRenderer = list[num] as LiteralLayoutRenderer;
				LiteralLayoutRenderer literalLayoutRenderer2 = list[num + 1] as LiteralLayoutRenderer;
				if (literalLayoutRenderer != null && literalLayoutRenderer2 != null)
				{
					LiteralLayoutRenderer literalLayoutRenderer3 = literalLayoutRenderer;
					literalLayoutRenderer3.Text += literalLayoutRenderer2.Text;
					list.RemoveAt(num + 1);
				}
				else
				{
					num++;
				}
			}
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x0000E150 File Offset: 0x0000C350
		private static LayoutRenderer ConvertToLiteral(LayoutRenderer renderer)
		{
			return new LiteralLayoutRenderer(renderer.Render(LogEventInfo.CreateNullEvent()));
		}
	}
}
