using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200001D RID: 29
	internal class JNSBL
	{
		// Token: 0x060004F9 RID: 1273 RVA: 0x0001B730 File Offset: 0x00019930
		internal static void a(Graphics A_0, Rectangle A_1, JNSDG A_2)
		{
			SmoothingMode smoothingMode = A_0.SmoothingMode;
			A_0.SmoothingMode = SmoothingMode.AntiAlias;
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(A_1, 1, 1), Color.FromArgb(128, A_2.bA), Color.FromArgb(128, A_2.bB), 0f);
			Pen pen = new Pen(Color.FromArgb(96, A_2.bA), 2f);
			Rectangle rect = Rectangle.Inflate(A_1, 1, 1);
			rect.Height--;
			Pen pen2 = new Pen(linearGradientBrush, 3f);
			A_1.Inflate(-1, -1);
			A_0.DrawEllipse(pen2, A_1);
			A_0.DrawArc(pen, A_1, 90f, 90f);
			rect = A_1;
			rect.Width++;
			A_0.DrawArc(pen2, rect, 180f, 270f);
			pen.Dispose();
			pen2.Dispose();
			linearGradientBrush.Dispose();
			Rectangle rect2 = A_1;
			rect2.Height = rect2.Height / 2 + 1;
			LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(rect2, A_2.bD, A_2.bE, LinearGradientMode.Vertical);
			A_0.FillEllipse(linearGradientBrush2, A_1);
			linearGradientBrush2.Dispose();
			rect2 = A_1;
			rect2.Y += rect2.Height / 2;
			rect2.Height /= 2;
			rect2.Offset(0, -1);
			linearGradientBrush2 = new LinearGradientBrush(rect2, A_2.bF, A_2.bG, LinearGradientMode.Vertical);
			GraphicsPath graphicsPath = new GraphicsPath();
			rect2 = A_1;
			rect2.Y--;
			graphicsPath.AddArc(rect2, 0f, 180f);
			A_0.FillPath(linearGradientBrush2, graphicsPath);
			linearGradientBrush2.Dispose();
			graphicsPath.Dispose();
			graphicsPath = new GraphicsPath();
			graphicsPath.AddEllipse(A_1);
			PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
			pathGradientBrush.Blend = new Blend
			{
				Factors = new float[]
				{
					0f,
					0.8f,
					1f
				},
				Positions = new float[]
				{
					0f,
					0.5f,
					1f
				}
			};
			pathGradientBrush.CenterPoint = new PointF((float)(A_1.X + A_1.Width / 2), (float)A_1.Bottom);
			pathGradientBrush.CenterColor = A_2.bH;
			pathGradientBrush.SurroundColors = new Color[]
			{
				Color.Transparent
			};
			A_0.FillPath(pathGradientBrush, graphicsPath);
			pathGradientBrush.Dispose();
			LinearGradientBrush linearGradientBrush3 = new LinearGradientBrush(Rectangle.Inflate(A_1, 1, 1), Color.FromArgb(255, A_2.bC), Color.FromArgb(128, A_2.bC), 90f);
			linearGradientBrush3.SetSigmaBellShape(0.5f);
			pen2 = new Pen(linearGradientBrush3);
			A_0.DrawEllipse(pen2, A_1);
			pen2.Dispose();
			linearGradientBrush3.Dispose();
			A_0.SmoothingMode = smoothingMode;
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x0001BA18 File Offset: 0x00019C18
		internal static void a(Graphics A_0, Rectangle A_1, int A_2, JNSDG A_3)
		{
			SmoothingMode smoothingMode = A_0.SmoothingMode;
			A_0.SmoothingMode = SmoothingMode.AntiAlias;
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(A_1, 1, 1), Color.FromArgb(A_2 / 2, A_3.bA), Color.FromArgb(A_2 / 2, A_3.bB), 0f);
			Rectangle rectangle = Rectangle.Inflate(A_1, 1, 1);
			rectangle.Height--;
			Pen pen = new Pen(linearGradientBrush, 3f);
			A_1.Inflate(-1, -1);
			A_0.DrawEllipse(pen, A_1);
			A_0.DrawArc(pen, A_1, 180f, 270f);
			rectangle = A_1;
			rectangle.Width++;
			pen.Dispose();
			pen = new Pen(linearGradientBrush, 4f);
			A_0.DrawArc(pen, A_1, -15f, 105f);
			pen.Dispose();
			linearGradientBrush.Dispose();
			Rectangle rect = A_1;
			rect.Height = rect.Height / 2 + 1;
			LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(rect, Color.FromArgb(A_2, A_3.bJ), Color.FromArgb(A_2, A_3.bK), LinearGradientMode.Vertical);
			A_0.FillEllipse(linearGradientBrush2, A_1);
			linearGradientBrush2.Dispose();
			Pen pen2 = new Pen(Color.FromArgb(A_2 / 4, Color.White), 1f);
			A_0.DrawArc(pen2, new Rectangle(A_1.X + 1, A_1.Y + 1, A_1.Width - 2, A_1.Height - 2), 180f, 180f);
			pen2.Dispose();
			rect = A_1;
			rect.Y += rect.Height / 2;
			rect.Height /= 2;
			rect.Offset(0, -1);
			linearGradientBrush2 = new LinearGradientBrush(rect, Color.FromArgb(A_2, A_3.bL), Color.FromArgb(A_2, A_3.bM), LinearGradientMode.Vertical);
			GraphicsPath graphicsPath = new GraphicsPath();
			rect = A_1;
			rect.Offset(0, -1);
			graphicsPath.AddArc(rect, 0f, 180f);
			A_0.FillPath(linearGradientBrush2, graphicsPath);
			linearGradientBrush2.Dispose();
			graphicsPath.Dispose();
			graphicsPath = new GraphicsPath();
			graphicsPath.AddEllipse(A_1);
			PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
			pathGradientBrush.Blend = new Blend
			{
				Factors = new float[]
				{
					0f,
					0.8f,
					1f
				},
				Positions = new float[]
				{
					0f,
					0.6f,
					1f
				}
			};
			pathGradientBrush.CenterPoint = new PointF((float)(A_1.X + A_1.Width / 2), (float)A_1.Bottom);
			pathGradientBrush.CenterColor = Color.FromArgb(A_2, A_3.bN);
			pathGradientBrush.SurroundColors = new Color[]
			{
				Color.Transparent
			};
			A_0.FillPath(pathGradientBrush, graphicsPath);
			pathGradientBrush.Dispose();
			pathGradientBrush = new PathGradientBrush(graphicsPath);
			pathGradientBrush.Blend = new Blend
			{
				Factors = new float[]
				{
					0f,
					0.3f,
					1f
				},
				Positions = new float[]
				{
					0f,
					0.8f,
					1f
				}
			};
			pathGradientBrush.CenterPoint = new PointF((float)(A_1.X + A_1.Width / 2), (float)A_1.Bottom);
			pathGradientBrush.CenterColor = Color.FromArgb(A_2 * 8 / 10, Color.White);
			pathGradientBrush.SurroundColors = new Color[]
			{
				Color.Transparent
			};
			A_0.FillPath(pathGradientBrush, graphicsPath);
			pathGradientBrush.Dispose();
			pen = new Pen(Color.FromArgb(A_2, A_3.bI));
			A_0.DrawEllipse(pen, A_1);
			pen.Dispose();
			A_0.SmoothingMode = smoothingMode;
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x0001BDF4 File Offset: 0x00019FF4
		internal static void b(Graphics A_0, Rectangle A_1, JNSDG A_2)
		{
			SmoothingMode smoothingMode = A_0.SmoothingMode;
			A_0.SmoothingMode = SmoothingMode.AntiAlias;
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(A_1, 1, 1), Color.FromArgb(128, A_2.bA), Color.FromArgb(128, A_2.bB), 0f);
			Pen pen = new Pen(Color.FromArgb(96, A_2.bA), 2f);
			Rectangle rect = Rectangle.Inflate(A_1, 1, 1);
			rect.Height--;
			Pen pen2 = new Pen(linearGradientBrush, 3f);
			A_1.Inflate(-1, -1);
			A_0.DrawEllipse(pen2, A_1);
			A_0.DrawArc(pen, A_1, 90f, 90f);
			rect = A_1;
			rect.Width++;
			A_0.DrawArc(pen2, rect, 180f, 270f);
			pen.Dispose();
			pen2.Dispose();
			linearGradientBrush.Dispose();
			Rectangle rect2 = A_1;
			rect2.Height = rect2.Height / 2 + 1;
			LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(rect2, A_2.bP, A_2.bQ, LinearGradientMode.Vertical);
			linearGradientBrush2.SetSigmaBellShape(0.8f, 0.5f);
			A_0.FillEllipse(linearGradientBrush2, A_1);
			linearGradientBrush2.Dispose();
			Pen pen3 = new Pen(Color.FromArgb(128, Color.White));
			A_0.DrawEllipse(pen3, Rectangle.Inflate(A_1, -2, -2));
			pen3.Dispose();
			rect2 = A_1;
			rect2.Y += rect2.Height / 2;
			rect2.Height /= 2;
			rect2.Offset(0, -1);
			linearGradientBrush2 = new LinearGradientBrush(rect2, A_2.bR, A_2.bS, LinearGradientMode.Vertical);
			GraphicsPath graphicsPath = new GraphicsPath();
			rect2 = A_1;
			rect2.Offset(0, -1);
			graphicsPath.AddArc(rect2, 0f, 180f);
			A_0.FillPath(linearGradientBrush2, graphicsPath);
			linearGradientBrush2.Dispose();
			graphicsPath.Dispose();
			graphicsPath = new GraphicsPath();
			graphicsPath.AddEllipse(A_1);
			graphicsPath = new GraphicsPath();
			graphicsPath.AddEllipse(A_1);
			PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
			pathGradientBrush.Blend = new Blend
			{
				Factors = new float[]
				{
					0f,
					0.8f,
					1f
				},
				Positions = new float[]
				{
					0f,
					0.6f,
					1f
				}
			};
			pathGradientBrush.CenterPoint = new PointF((float)(A_1.X + A_1.Width / 2), (float)A_1.Bottom);
			pathGradientBrush.CenterColor = A_2.bT;
			pathGradientBrush.SurroundColors = new Color[]
			{
				Color.Transparent
			};
			A_0.FillPath(pathGradientBrush, graphicsPath);
			pathGradientBrush.Dispose();
			pathGradientBrush = new PathGradientBrush(graphicsPath);
			pathGradientBrush.Blend = new Blend
			{
				Factors = new float[]
				{
					0f,
					0.15f,
					1f
				},
				Positions = new float[]
				{
					0f,
					0.7f,
					1f
				}
			};
			pathGradientBrush.CenterPoint = new PointF((float)(A_1.X + A_1.Width / 2), (float)A_1.Bottom);
			pathGradientBrush.CenterColor = Color.FromArgb(190, Color.White);
			pathGradientBrush.SurroundColors = new Color[]
			{
				Color.FromArgb(0, Color.White)
			};
			A_0.FillPath(pathGradientBrush, graphicsPath);
			pathGradientBrush.Dispose();
			pen2 = new Pen(A_2.bO);
			A_0.DrawEllipse(pen2, Rectangle.Inflate(A_1, -1, -1));
			pen2.Dispose();
			A_0.SmoothingMode = smoothingMode;
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x0001C1BC File Offset: 0x0001A3BC
		private static Rectangle a(Graphics A_0, Rectangle A_1, Rectangle A_2, bool A_3, Color A_4, Color A_5, Color A_6, Color A_7)
		{
			int alpha = 255;
			A_0.SmoothingMode = SmoothingMode.None;
			A_1.Width--;
			int num = Convert.ToInt32(Math.Round((double)((float)A_2.Height * 0.37f))) - 1;
			A_1 = new Rectangle(A_1.X, A_1.Y, A_1.Width, num + 1);
			if (A_3)
			{
				A_1.Height += 2;
			}
			Rectangle rect = A_1;
			rect.Y--;
			rect.Height += 2;
			Brush brush = new LinearGradientBrush(rect, Color.FromArgb(alpha, A_4), Color.FromArgb(alpha, A_5), LinearGradientMode.Vertical);
			A_1.Height++;
			A_0.FillRectangle(brush, A_1);
			brush.Dispose();
			A_1 = Rectangle.FromLTRB(A_1.X, A_1.Y + num, A_1.Right, A_2.Bottom - 2);
			if (A_3)
			{
				A_1.Y += 2;
			}
			rect = A_1;
			brush = new LinearGradientBrush(rect, Color.FromArgb(alpha, A_6), Color.FromArgb(alpha, A_7), LinearGradientMode.Vertical);
			A_1.Y++;
			A_1.Height--;
			A_0.FillRectangle(brush, A_1);
			brush.Dispose();
			return A_1;
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x0001C308 File Offset: 0x0001A508
		private static Rectangle b(Graphics A_0, Rectangle A_1, Rectangle A_2, bool A_3, Color A_4, Color A_5, Color A_6, Color A_7)
		{
			A_1.Width--;
			int num = A_1.Height / 2;
			A_1 = new Rectangle(A_1.X, A_1.Y, A_1.Width, num);
			if (A_3)
			{
				A_1.Height += 2;
			}
			Rectangle rect = A_1;
			rect.Y--;
			rect.Height++;
			if (rect.Height > 0)
			{
				Brush brush = new LinearGradientBrush(rect, A_4, A_5, LinearGradientMode.Vertical);
				A_0.FillRectangle(brush, A_1);
				brush.Dispose();
			}
			A_1 = Rectangle.FromLTRB(A_1.X, A_1.Y + num, A_1.Right, A_2.Bottom - 2);
			if (A_3)
			{
				A_1.Y += 2;
			}
			rect = A_1;
			rect.Y--;
			rect.Height++;
			if (rect.Height > 0)
			{
				Brush brush = new LinearGradientBrush(rect, A_6, A_7, LinearGradientMode.Vertical);
				A_0.FillRectangle(brush, A_1);
				brush.Dispose();
			}
			return A_1;
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x0001C420 File Offset: 0x0001A620
		private static Rectangle a(Graphics A_0, Rectangle A_1, Rectangle A_2, bool A_3, Color A_4, Color A_5, Color A_6, Color A_7, float A_8)
		{
			A_4 = JNSDL.a(A_4, Color.White, A_8);
			A_5 = JNSDL.a(A_5, Color.White, A_8);
			A_6 = JNSDL.a(A_6, Color.White, A_8);
			A_7 = JNSDL.a(A_7, Color.White, A_8);
			int num = A_1.Height / 4 + 1;
			if (A_1.Height % 4 != 0)
			{
				num++;
			}
			A_1 = new Rectangle(A_1.X, A_1.Y, A_1.Width, num);
			if (A_3)
			{
				A_1.Height += 2;
			}
			Rectangle rect = A_1;
			rect.Y--;
			rect.Height += 2;
			Brush brush = new LinearGradientBrush(rect, A_4, A_5, LinearGradientMode.Vertical);
			A_0.FillRectangle(brush, A_1);
			brush.Dispose();
			A_1 = Rectangle.FromLTRB(A_1.X, A_1.Y + num, A_1.Right, A_2.Bottom);
			if (A_3)
			{
				A_1.Y += 2;
			}
			rect = A_1;
			rect.Y--;
			rect.Height++;
			brush = new LinearGradientBrush(rect, A_6, A_7, LinearGradientMode.Vertical);
			A_0.FillRectangle(brush, A_1);
			brush.Dispose();
			return A_1;
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x0001C564 File Offset: 0x0001A764
		private static void a(Graphics A_0, Rectangle A_1, Color A_2, bool A_3)
		{
			Rectangle empty = Rectangle.Empty;
			if (!A_3)
			{
				empty = new Rectangle(A_1.X - A_1.Width / 8, A_1.Top + 1, A_1.Width + A_1.Width / 4, A_1.Height * 2 - 2);
			}
			else
			{
				empty = new Rectangle(A_1.X - A_1.Width / 4, A_1.Top - 1, A_1.Width + A_1.Width / 2, A_1.Height * 2 + 2);
			}
			if (empty.Width <= 0 || empty.Height <= 0)
			{
				return;
			}
			Region clip = A_0.Clip;
			Region region = new Region(A_1);
			A_0.Clip = region;
			A_0.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddEllipse(empty);
			PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
			pathGradientBrush.CenterColor = A_2;
			if (A_3)
			{
				pathGradientBrush.SurroundColors = new Color[]
				{
					Color.FromArgb(8, A_2)
				};
			}
			else
			{
				pathGradientBrush.SurroundColors = new Color[]
				{
					Color.Transparent
				};
			}
			pathGradientBrush.CenterPoint = new Point(A_1.X + A_1.Width / 2, A_1.Y + A_1.Height);
			A_0.FillRectangle(pathGradientBrush, A_1);
			pathGradientBrush.Dispose();
			A_0.Clip = clip;
			region.Dispose();
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0001C6E0 File Offset: 0x0001A8E0
		internal static void a(Graphics A_0, Rectangle A_1, JNSDG A_2, bool A_3)
		{
			int alpha = 255;
			SmoothingMode smoothingMode = A_0.SmoothingMode;
			A_0.SmoothingMode = SmoothingMode.None;
			Rectangle rect = new Rectangle(A_1.X, A_1.Top - 1, A_1.Width, A_1.Height + 1);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, Color.FromArgb(alpha, A_2.aS), Color.FromArgb(alpha, A_2.aT), LinearGradientMode.Vertical);
			linearGradientBrush.Blend = new Blend
			{
				Positions = new float[]
				{
					0f,
					0.63f,
					1f
				},
				Factors = new float[]
				{
					0f,
					0f,
					1f
				}
			};
			using (Pen pen = new Pen(linearGradientBrush))
			{
				GraphicsPath graphicsPath = new GraphicsPath();
				graphicsPath.AddLine(A_1.X + 1, A_1.Top, A_1.Right - 2, A_1.Top);
				graphicsPath.AddLine(A_1.Right - 2, A_1.Top, A_1.Right - 2, A_1.Top + 1);
				graphicsPath.AddLine(A_1.Right - 1, A_1.Top + 1, A_1.Right - 1, A_1.Bottom - 2);
				graphicsPath.AddLine(A_1.Right - 1, A_1.Bottom - 2, A_1.Right - 2, A_1.Bottom - 2);
				graphicsPath.AddLine(A_1.Right - 2, A_1.Bottom - 1, A_1.X + 1, A_1.Bottom - 1);
				graphicsPath.AddLine(A_1.X + 1, A_1.Bottom - 1, A_1.X + 1, A_1.Bottom - 2);
				graphicsPath.AddLine(A_1.X, A_1.Bottom - 2, A_1.X, A_1.Y + 1);
				graphicsPath.AddLine(A_1.X, A_1.Top + 1, A_1.X + 1, A_1.Top + 1);
				A_0.DrawPath(pen, graphicsPath);
				graphicsPath.Dispose();
			}
			linearGradientBrush.Dispose();
			Rectangle rectangle = A_1;
			rectangle.Inflate(-1, -1);
			if (A_3)
			{
				rectangle = JNSBL.b(A_0, rectangle, A_1, true, A_2.aU, A_2.aV, A_2.aY, A_2.aZ);
			}
			else
			{
				rectangle = JNSBL.a(A_0, rectangle, A_1, true, A_2.aU, A_2.aV, A_2.aY, A_2.aZ);
			}
			JNSBL.a(A_0, rectangle, A_2.aW, true);
			if (!A_3)
			{
				JNSBL.a(A_0, rectangle, A_2.aX, false);
			}
			rectangle = Rectangle.Inflate(A_1, -1, -1);
			rect = Rectangle.Inflate(A_1, -1, -1);
			rect.Y--;
			rect.Height += 3;
			LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(rect, Color.FromArgb(alpha, A_2.ba), Color.FromArgb(alpha, A_2.bc), LinearGradientMode.Vertical);
			linearGradientBrush2.InterpolationColors = new ColorBlend
			{
				Colors = new Color[]
				{
					A_2.ba,
					A_2.bb,
					A_2.bb,
					A_2.bc
				},
				Positions = new float[]
				{
					0f,
					0.5f,
					0.75f,
					1f
				}
			};
			Rectangle rect2 = Rectangle.Inflate(A_1, -1, -1);
			using (Pen pen2 = new Pen(linearGradientBrush2))
			{
				rect2.Width--;
				A_0.DrawRectangle(pen2, rect2);
				A_0.DrawLine(pen2, rect2.X, rect2.Bottom - 1, rect2.X + 2, rect2.Bottom - 1);
				A_0.DrawLine(pen2, rect2.Right, rect2.Bottom - 1, rect2.Right - 2, rect2.Bottom - 1);
				Pen pen3 = new Pen(A_2.bb);
				A_0.DrawLine(pen3, rect2.Right, rect2.Y + rect2.Height / 2, rect2.Right, rect2.Y + 3 * rect2.Height / 4);
				A_0.DrawLine(pen3, rect2.X, rect2.Y + rect2.Height / 2, rect2.X, rect2.Y + 3 * rect2.Height / 4);
				pen3.Dispose();
			}
			linearGradientBrush2.Dispose();
			A_0.SmoothingMode = SmoothingMode.None;
			rectangle.Inflate(-1, -1);
			LinearGradientBrush linearGradientBrush3;
			if (!A_3)
			{
				linearGradientBrush3 = new LinearGradientBrush(Rectangle.Inflate(rectangle, 1, 1), Color.FromArgb(12, A_2.aS), Color.FromArgb(40, A_2.aS), LinearGradientMode.Vertical);
				Blend blend = new Blend();
				blend.Positions = new float[]
				{
					0f,
					0.5f,
					1f
				};
				Blend blend2 = blend;
				float[] array = new float[3];
				array[1] = 1f;
				blend2.Factors = array;
				linearGradientBrush3.Blend = blend;
				A_0.FillRectangle(linearGradientBrush3, rectangle.X, rectangle.Y, 2, rectangle.Height);
				A_0.FillRectangle(linearGradientBrush3, rectangle.Right - 2, rectangle.Y, 2, rectangle.Height);
				linearGradientBrush3.Dispose();
			}
			rect = A_1;
			if (A_3)
			{
				rect.Height = 4;
			}
			else
			{
				rect.Height = 5;
			}
			rect.Inflate(-1, 0);
			linearGradientBrush3 = new LinearGradientBrush(rect, Color.FromArgb(168, A_2.aS), Color.Transparent, LinearGradientMode.Vertical);
			A_0.FillRectangle(linearGradientBrush3, rect);
			linearGradientBrush3.Dispose();
			A_0.SmoothingMode = smoothingMode;
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x0001CCE0 File Offset: 0x0001AEE0
		internal static void b(Graphics A_0, Rectangle A_1, JNSDG A_2, bool A_3)
		{
			int alpha = 120;
			SmoothingMode smoothingMode = A_0.SmoothingMode;
			Rectangle a_ = A_1;
			a_.Inflate(-1, -1);
			a_ = JNSBL.b(A_0, a_, A_1, false, Color.FromArgb(alpha, A_2.aH), Color.FromArgb(alpha, A_2.aI), Color.FromArgb(alpha, A_2.aJ), Color.FromArgb(alpha, A_2.aK));
			JNSBL.a(A_0, a_, Color.FromArgb(alpha, A_2.aN), false);
			Rectangle rect = Rectangle.Inflate(A_1, -1, -1);
			rect.Y--;
			rect.Height++;
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, Color.FromArgb(alpha, A_2.aL), Color.FromArgb(alpha, A_2.aM), LinearGradientMode.Vertical);
			Rectangle rect2 = Rectangle.Inflate(A_1, -1, -1);
			using (Pen pen = new Pen(linearGradientBrush))
			{
				rect2.Width--;
				rect2.Height--;
				A_0.DrawRectangle(pen, rect2);
			}
			linearGradientBrush.Dispose();
			LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(rect2, Color.FromArgb(32, Color.White), Color.FromArgb(192, Color.White), LinearGradientMode.Horizontal);
			Blend blend = new Blend(3);
			blend.Positions = new float[]
			{
				0f,
				0.5f,
				1f
			};
			Blend blend2 = blend;
			float[] array = new float[3];
			array[1] = 1f;
			blend2.Factors = array;
			linearGradientBrush2.Blend = blend;
			using (Pen pen2 = new Pen(linearGradientBrush2))
			{
				A_0.DrawLine(pen2, rect2.Right, rect2.Bottom, rect2.X, rect2.Bottom);
			}
			linearGradientBrush2.Dispose();
			int num = 67;
			if (A_1.Height + 1 > num)
			{
				num = A_1.Height + 1;
			}
			rect = new Rectangle(A_1.X, A_1.Top - 1, A_1.Width, num);
			LinearGradientBrush linearGradientBrush3 = new LinearGradientBrush(rect, Color.FromArgb(alpha, A_2.aE), Color.FromArgb(alpha, A_2.aG), LinearGradientMode.Vertical);
			linearGradientBrush3.InterpolationColors = new ColorBlend(4)
			{
				Colors = new Color[]
				{
					Color.FromArgb(alpha, A_2.aE),
					Color.FromArgb(alpha, A_2.aF),
					Color.FromArgb(alpha, A_2.aF),
					Color.FromArgb(alpha, A_2.aG)
				},
				Positions = new float[]
				{
					0f,
					0.5f,
					0.63f,
					1f
				}
			};
			A_0.SmoothingMode = SmoothingMode.AntiAlias;
			using (Pen pen3 = new Pen(linearGradientBrush3))
			{
				GraphicsPath graphicsPath = new GraphicsPath();
				graphicsPath.AddLine(A_1.X + 1, A_1.Top, A_1.Right - 2, A_1.Top);
				graphicsPath.AddLine(A_1.Right - 2, A_1.Top, A_1.Right - 2, A_1.Top + 1);
				graphicsPath.AddLine(A_1.Right - 1, A_1.Top + 1, A_1.Right - 1, A_1.Bottom - 2);
				graphicsPath.AddLine(A_1.Right - 1, A_1.Bottom - 2, A_1.Right - 2, A_1.Bottom - 2);
				graphicsPath.AddLine(A_1.Right - 2, A_1.Bottom - 1, A_1.X + 1, A_1.Bottom - 1);
				graphicsPath.AddLine(A_1.X + 1, A_1.Bottom - 1, A_1.X + 1, A_1.Bottom - 2);
				graphicsPath.AddLine(A_1.X, A_1.Bottom - 2, A_1.X, A_1.Y + 1);
				graphicsPath.AddLine(A_1.X, A_1.Top + 1, A_1.X + 1, A_1.Top + 1);
				A_0.DrawPath(pen3, graphicsPath);
				graphicsPath.Dispose();
			}
			linearGradientBrush3.Dispose();
			A_0.SmoothingMode = smoothingMode;
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x0001D174 File Offset: 0x0001B374
		internal static void c(Graphics A_0, Rectangle A_1, JNSDG A_2, bool A_3)
		{
			int alpha = 255;
			SmoothingMode smoothingMode = A_0.SmoothingMode;
			Rectangle a_ = A_1;
			a_.Inflate(-1, -1);
			if (A_3)
			{
				a_ = JNSBL.b(A_0, a_, A_1, false, A_2.bp, A_2.bq, A_2.bt, A_2.bu);
			}
			else
			{
				a_ = JNSBL.a(A_0, a_, A_1, false, A_2.bp, A_2.bq, A_2.bt, A_2.bu);
			}
			JNSBL.a(A_0, a_, A_2.br, true);
			if (!A_3)
			{
				JNSBL.a(A_0, a_, A_2.bs, false);
			}
			Rectangle rect = Rectangle.Inflate(A_1, -1, -1);
			rect.Y--;
			rect.Height++;
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, Color.FromArgb(alpha, A_2.bv), Color.FromArgb(alpha, A_2.bx), LinearGradientMode.Vertical);
			linearGradientBrush.InterpolationColors = new ColorBlend
			{
				Colors = new Color[]
				{
					A_2.bv,
					A_2.bw,
					A_2.bw,
					A_2.bx
				},
				Positions = new float[]
				{
					0f,
					0.4f,
					0.6f,
					1f
				}
			};
			Rectangle rect2 = Rectangle.Inflate(A_1, -1, -1);
			using (Pen pen = new Pen(linearGradientBrush))
			{
				rect2.Width--;
				rect2.Height--;
				A_0.DrawRectangle(pen, rect2);
			}
			linearGradientBrush.Dispose();
			LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(rect2, Color.FromArgb(32, Color.White), Color.FromArgb(192, Color.White), LinearGradientMode.Horizontal);
			Blend blend = new Blend(3);
			blend.Positions = new float[]
			{
				0f,
				0.5f,
				1f
			};
			Blend blend2 = blend;
			float[] array = new float[3];
			array[1] = 1f;
			blend2.Factors = array;
			linearGradientBrush2.Blend = blend;
			using (Pen pen2 = new Pen(linearGradientBrush2))
			{
				A_0.DrawLine(pen2, rect2.Right, rect2.Bottom, rect2.X, rect2.Bottom);
			}
			linearGradientBrush2.Dispose();
			rect = new Rectangle(A_1.X, A_1.Top - 1, A_1.Width, A_1.Height + 1);
			LinearGradientBrush linearGradientBrush3 = new LinearGradientBrush(rect, Color.FromArgb(alpha, A_2.bn), Color.FromArgb(alpha, A_2.bo), LinearGradientMode.Vertical);
			A_0.SmoothingMode = SmoothingMode.AntiAlias;
			using (Pen pen3 = new Pen(linearGradientBrush3))
			{
				GraphicsPath graphicsPath = new GraphicsPath();
				graphicsPath.AddLine(A_1.X + 1, A_1.Top, A_1.Right - 2, A_1.Top);
				graphicsPath.AddLine(A_1.Right - 2, A_1.Top, A_1.Right - 2, A_1.Top + 1);
				graphicsPath.AddLine(A_1.Right - 1, A_1.Top + 1, A_1.Right - 1, A_1.Bottom - 2);
				graphicsPath.AddLine(A_1.Right - 1, A_1.Bottom - 2, A_1.Right - 2, A_1.Bottom - 2);
				graphicsPath.AddLine(A_1.Right - 2, A_1.Bottom - 1, A_1.X + 1, A_1.Bottom - 1);
				graphicsPath.AddLine(A_1.X + 1, A_1.Bottom - 1, A_1.X + 1, A_1.Bottom - 2);
				graphicsPath.AddLine(A_1.X, A_1.Bottom - 2, A_1.X, A_1.Y + 1);
				graphicsPath.AddLine(A_1.X, A_1.Top + 1, A_1.X + 1, A_1.Top + 1);
				A_0.DrawPath(pen3, graphicsPath);
				graphicsPath.Dispose();
			}
			linearGradientBrush3.Dispose();
			A_0.SmoothingMode = SmoothingMode.None;
			rect = A_1;
			rect.Inflate(-1, 0);
			if (A_3)
			{
				rect.Height = 3;
			}
			else
			{
				rect.Height = 4;
			}
			LinearGradientBrush linearGradientBrush4 = new LinearGradientBrush(rect, Color.FromArgb(192, A_2.bd), Color.Transparent, LinearGradientMode.Vertical);
			A_0.FillRectangle(linearGradientBrush4, rect);
			linearGradientBrush4.Dispose();
			A_0.SmoothingMode = smoothingMode;
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x0001D64C File Offset: 0x0001B84C
		internal static void d(Graphics A_0, Rectangle A_1, JNSDG A_2, bool A_3)
		{
			int alpha = 255;
			SmoothingMode smoothingMode = A_0.SmoothingMode;
			A_0.SmoothingMode = SmoothingMode.AntiAlias;
			Rectangle rect = new Rectangle(A_1.X, A_1.Top - 1, A_1.Width, A_1.Height + 1);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, Color.FromArgb(alpha, A_2.bd), Color.FromArgb(alpha, A_2.be), LinearGradientMode.Vertical);
			linearGradientBrush.Blend = new Blend
			{
				Positions = new float[]
				{
					0f,
					0.63f,
					1f
				},
				Factors = new float[]
				{
					0f,
					0f,
					1f
				}
			};
			using (Pen pen = new Pen(linearGradientBrush))
			{
				GraphicsPath graphicsPath = new GraphicsPath();
				graphicsPath.AddLine(A_1.X + 1, A_1.Top, A_1.Right - 2, A_1.Top);
				graphicsPath.AddLine(A_1.Right - 2, A_1.Top, A_1.Right - 2, A_1.Top + 1);
				graphicsPath.AddLine(A_1.Right - 1, A_1.Top + 1, A_1.Right - 1, A_1.Bottom - 2);
				graphicsPath.AddLine(A_1.Right - 1, A_1.Bottom - 2, A_1.Right - 2, A_1.Bottom - 2);
				graphicsPath.AddLine(A_1.Right - 2, A_1.Bottom - 1, A_1.X + 1, A_1.Bottom - 1);
				graphicsPath.AddLine(A_1.X + 1, A_1.Bottom - 1, A_1.X + 1, A_1.Bottom - 2);
				graphicsPath.AddLine(A_1.X, A_1.Bottom - 2, A_1.X, A_1.Y + 1);
				graphicsPath.AddLine(A_1.X, A_1.Top + 1, A_1.X + 1, A_1.Top + 1);
				A_0.DrawPath(pen, graphicsPath);
				graphicsPath.Dispose();
			}
			linearGradientBrush.Dispose();
			Rectangle a_ = A_1;
			a_.Inflate(-1, -1);
			A_0.SmoothingMode = SmoothingMode.None;
			if (A_3)
			{
				a_ = JNSBL.b(A_0, a_, A_1, false, A_2.bf, A_2.bg, A_2.bi, A_2.bj);
			}
			else
			{
				A_1.Height++;
				a_ = JNSBL.a(A_0, a_, A_1, false, A_2.bf, A_2.bg, A_2.bi, A_2.bj);
			}
			A_0.SmoothingMode = SmoothingMode.AntiAlias;
			A_1.Height--;
			JNSBL.a(A_0, a_, A_2.bh, true);
			if (!A_3)
			{
				JNSBL.a(A_0, a_, Color.FromArgb(144, Color.White), false);
			}
			rect = Rectangle.Inflate(A_1, -1, -1);
			rect.Y--;
			rect.Height += 3;
			LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(rect, Color.FromArgb(alpha, A_2.bk), Color.FromArgb(alpha, A_2.bm), LinearGradientMode.Vertical);
			linearGradientBrush2.InterpolationColors = new ColorBlend
			{
				Colors = new Color[]
				{
					A_2.bk,
					A_2.bl,
					A_2.bl,
					A_2.bm
				},
				Positions = new float[]
				{
					0f,
					0.5f,
					0.75f,
					1f
				}
			};
			Rectangle rect2 = Rectangle.Inflate(A_1, -1, -1);
			using (Pen pen2 = new Pen(linearGradientBrush2))
			{
				rect2.Width--;
				A_0.DrawRectangle(pen2, rect2);
				A_0.DrawLine(pen2, rect2.X, rect2.Bottom - 1, rect2.X + 2, rect2.Bottom - 1);
				A_0.DrawLine(pen2, rect2.Right, rect2.Bottom - 1, rect2.Right - 2, rect2.Bottom - 1);
			}
			linearGradientBrush2.Dispose();
			LinearGradientBrush linearGradientBrush3 = new LinearGradientBrush(rect2, Color.FromArgb(0, Color.White), Color.FromArgb(160, Color.White), LinearGradientMode.Horizontal);
			linearGradientBrush3.SetSigmaBellShape(0.5f, 0.95f);
			using (Pen pen3 = new Pen(linearGradientBrush3))
			{
				A_0.DrawLine(pen3, rect2.Right, rect2.Bottom, rect2.X, rect2.Bottom);
			}
			linearGradientBrush3.Dispose();
			A_0.SmoothingMode = SmoothingMode.None;
			if (!A_3)
			{
				rect = A_1;
				rect.Inflate(-1, 0);
				rect.Height = 4;
				LinearGradientBrush linearGradientBrush4 = new LinearGradientBrush(rect, Color.FromArgb(192, A_2.bd), Color.Transparent, LinearGradientMode.Vertical);
				A_0.FillRectangle(linearGradientBrush4, rect);
				linearGradientBrush4.Dispose();
			}
			A_0.SmoothingMode = smoothingMode;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0001DBA8 File Offset: 0x0001BDA8
		internal static void a(Graphics A_0, Rectangle A_1, JNSDG A_2, bool A_3, bool A_4)
		{
			SmoothingMode smoothingMode = A_0.SmoothingMode;
			A_0.SmoothingMode = SmoothingMode.None;
			A_1.Height--;
			A_1.Width--;
			Rectangle rectangle = A_1;
			rectangle.Inflate(1, 0);
			Rectangle rectangle2 = rectangle;
			float a_ = 0.75f;
			if (A_4)
			{
				a_ = 1f;
				Color a_2 = JNSDL.a(A_2.aY, A_2.br, 0.75f);
				Color a_3 = JNSDL.a(A_2.aZ, A_2.br, 0.75f);
				rectangle = JNSBL.a(A_0, rectangle, A_1, false, A_2.aU, A_2.aV, a_2, a_3, a_);
				JNSBL.a(A_0, Rectangle.Inflate(rectangle, 1, 0), A_2.br, true);
				JNSBL.a(A_0, Rectangle.Inflate(rectangle, 1, 0), A_2.bs, true);
			}
			else if (A_3)
			{
				if (A_3)
				{
					a_ = 1f;
				}
				rectangle = JNSBL.a(A_0, rectangle, A_1, false, JNSDL.a(A_2.aU, Color.White, 0.75f), A_2.aU, A_2.bv, A_2.bv, a_);
				JNSBL.a(A_0, rectangle, A_2.br, false);
				JNSBL.a(A_0, rectangle, A_2.bs, false);
			}
			else
			{
				rectangle = JNSBL.a(A_0, rectangle, A_1, false, A_2.bf, A_2.bg, A_2.bi, A_2.bj, a_);
				JNSBL.a(A_0, rectangle, A_2.bh, true);
			}
			A_0.SmoothingMode = SmoothingMode.None;
			rectangle = rectangle2;
			if (!A_3)
			{
				using (Pen pen = new Pen(JNSDL.a(A_2.bd, Color.White, 0.5f)))
				{
					A_0.DrawLine(pen, rectangle.X, rectangle.Y, rectangle.Right - 1, rectangle.Y);
					if (A_4)
					{
						A_0.DrawLine(pen, rectangle.X, rectangle.Bottom, rectangle.Right - 1, rectangle.Bottom);
					}
				}
			}
			if (A_3 || A_4)
			{
				rectangle.Height = 3;
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rectangle, 0, 0), Color.FromArgb(192, A_2.bd), Color.Transparent, LinearGradientMode.Vertical);
				A_0.FillRectangle(linearGradientBrush, rectangle);
				linearGradientBrush.Dispose();
			}
			A_0.SmoothingMode = smoothingMode;
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0001DDEC File Offset: 0x0001BFEC
		internal static void e(Graphics A_0, Rectangle A_1, JNSDG A_2, bool A_3)
		{
			SmoothingMode smoothingMode = A_0.SmoothingMode;
			Rectangle a_ = A_1;
			a_.Inflate(-1, -1);
			if (A_3)
			{
				a_ = JNSBL.b(A_0, a_, A_1, false, A_2.aH, A_2.aI, A_2.aJ, A_2.aK);
			}
			else
			{
				a_ = JNSBL.a(A_0, a_, A_1, false, A_2.aH, A_2.aI, A_2.aJ, A_2.aK);
			}
			JNSBL.a(A_0, a_, A_2.aN, false);
			Rectangle rect = Rectangle.Inflate(A_1, -1, -1);
			rect.Y--;
			rect.Height++;
			if (rect.Height <= 0)
			{
				return;
			}
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, Color.FromArgb(255, A_2.aL), Color.FromArgb(255, A_2.aM), LinearGradientMode.Vertical);
			Rectangle rect2 = Rectangle.Inflate(A_1, -1, -1);
			using (Pen pen = new Pen(linearGradientBrush))
			{
				rect2.Width--;
				rect2.Height--;
				A_0.DrawRectangle(pen, rect2);
			}
			linearGradientBrush.Dispose();
			if (rect2.Height > 0 && rect2.Width > 0)
			{
				LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(rect2, Color.FromArgb(32, Color.White), Color.FromArgb(192, Color.White), LinearGradientMode.Horizontal);
				Blend blend = new Blend(3);
				blend.Positions = new float[]
				{
					0f,
					0.5f,
					1f
				};
				Blend blend2 = blend;
				float[] array = new float[3];
				array[1] = 1f;
				blend2.Factors = array;
				linearGradientBrush2.Blend = blend;
				using (Pen pen2 = new Pen(linearGradientBrush2))
				{
					A_0.DrawLine(pen2, rect2.Right, rect2.Bottom, rect2.X, rect2.Bottom);
				}
				linearGradientBrush2.Dispose();
			}
			int num = 67;
			if (A_1.Height + 1 > num)
			{
				num = A_1.Height + 1;
			}
			rect = new Rectangle(A_1.X, A_1.Top - 1, A_1.Width, num);
			LinearGradientBrush linearGradientBrush3 = new LinearGradientBrush(rect, A_2.aE, A_2.aG, LinearGradientMode.Vertical);
			linearGradientBrush3.InterpolationColors = new ColorBlend(4)
			{
				Colors = new Color[]
				{
					A_2.aE,
					A_2.aF,
					A_2.aF,
					A_2.aG
				},
				Positions = new float[]
				{
					0f,
					0.5f,
					0.63f,
					1f
				}
			};
			A_0.SmoothingMode = SmoothingMode.AntiAlias;
			using (Pen pen3 = new Pen(linearGradientBrush3))
			{
				GraphicsPath graphicsPath = new GraphicsPath();
				graphicsPath.AddLine(A_1.X + 1, A_1.Top, A_1.Right - 2, A_1.Top);
				graphicsPath.AddLine(A_1.Right - 2, A_1.Top, A_1.Right - 2, A_1.Top + 1);
				graphicsPath.AddLine(A_1.Right - 1, A_1.Top + 1, A_1.Right - 1, A_1.Bottom - 2);
				graphicsPath.AddLine(A_1.Right - 1, A_1.Bottom - 2, A_1.Right - 2, A_1.Bottom - 2);
				graphicsPath.AddLine(A_1.Right - 2, A_1.Bottom - 1, A_1.X + 1, A_1.Bottom - 1);
				graphicsPath.AddLine(A_1.X + 1, A_1.Bottom - 1, A_1.X + 1, A_1.Bottom - 2);
				graphicsPath.AddLine(A_1.X, A_1.Bottom - 2, A_1.X, A_1.Y + 1);
				graphicsPath.AddLine(A_1.X, A_1.Top + 1, A_1.X + 1, A_1.Top + 1);
				A_0.DrawPath(pen3, graphicsPath);
				graphicsPath.Dispose();
			}
			linearGradientBrush3.Dispose();
			A_0.SmoothingMode = smoothingMode;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0001E28C File Offset: 0x0001C48C
		internal static void f(Graphics A_0, Rectangle A_1, JNSDG A_2, bool A_3)
		{
			SmoothingMode smoothingMode = A_0.SmoothingMode;
			Rectangle a_ = A_1;
			a_.Inflate(-1, -1);
			Color a_2 = Color.FromArgb(250, 250, 250);
			Color a_3 = Color.FromArgb(228, 228, 228);
			Color a_4 = Color.FromArgb(202, 202, 202);
			Color a_5 = Color.FromArgb(214, 214, 214);
			Color baseColor = Color.FromArgb(247, 247, 247);
			Color baseColor2 = Color.FromArgb(230, 230, 230);
			Color color = Color.FromArgb(212, 212, 212);
			Color color2 = Color.FromArgb(222, 222, 222);
			if (A_3)
			{
				a_ = JNSBL.b(A_0, a_, A_1, false, a_2, a_3, a_4, a_5);
			}
			else
			{
				a_ = JNSBL.a(A_0, a_, A_1, false, a_2, a_3, a_4, a_5);
			}
			Rectangle rect = Rectangle.Inflate(A_1, -1, -1);
			rect.Y--;
			rect.Height++;
			if (rect.Height <= 0)
			{
				return;
			}
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, Color.FromArgb(255, baseColor), Color.FromArgb(255, baseColor2), LinearGradientMode.Vertical);
			Rectangle rect2 = Rectangle.Inflate(A_1, -1, -1);
			using (Pen pen = new Pen(linearGradientBrush))
			{
				rect2.Width--;
				rect2.Height--;
				A_0.DrawRectangle(pen, rect2);
			}
			linearGradientBrush.Dispose();
			LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(rect2, Color.FromArgb(32, Color.White), Color.FromArgb(192, Color.White), LinearGradientMode.Horizontal);
			Blend blend = new Blend(3);
			blend.Positions = new float[]
			{
				0f,
				0.5f,
				1f
			};
			Blend blend2 = blend;
			float[] array = new float[3];
			array[1] = 1f;
			blend2.Factors = array;
			linearGradientBrush2.Blend = blend;
			using (Pen pen2 = new Pen(linearGradientBrush2))
			{
				A_0.DrawLine(pen2, rect2.Right, rect2.Bottom, rect2.X, rect2.Bottom);
			}
			linearGradientBrush2.Dispose();
			int num = 67;
			if (A_1.Height + 1 > num)
			{
				num = A_1.Height + 1;
			}
			rect = new Rectangle(A_1.X, A_1.Top - 1, A_1.Width, num);
			LinearGradientBrush linearGradientBrush3 = new LinearGradientBrush(rect, color, color2, LinearGradientMode.Vertical);
			linearGradientBrush3.InterpolationColors = new ColorBlend(4)
			{
				Colors = new Color[]
				{
					color,
					color2,
					color2,
					color2
				},
				Positions = new float[]
				{
					0f,
					0.5f,
					0.63f,
					1f
				}
			};
			A_0.SmoothingMode = SmoothingMode.AntiAlias;
			using (Pen pen3 = new Pen(linearGradientBrush3))
			{
				GraphicsPath graphicsPath = new GraphicsPath();
				graphicsPath.AddLine(A_1.X + 1, A_1.Top, A_1.Right - 2, A_1.Top);
				graphicsPath.AddLine(A_1.Right - 2, A_1.Top, A_1.Right - 2, A_1.Top + 1);
				graphicsPath.AddLine(A_1.Right - 1, A_1.Top + 1, A_1.Right - 1, A_1.Bottom - 2);
				graphicsPath.AddLine(A_1.Right - 1, A_1.Bottom - 2, A_1.Right - 2, A_1.Bottom - 2);
				graphicsPath.AddLine(A_1.Right - 2, A_1.Bottom - 1, A_1.X + 1, A_1.Bottom - 1);
				graphicsPath.AddLine(A_1.X + 1, A_1.Bottom - 1, A_1.X + 1, A_1.Bottom - 2);
				graphicsPath.AddLine(A_1.X, A_1.Bottom - 2, A_1.X, A_1.Y + 1);
				graphicsPath.AddLine(A_1.X, A_1.Top + 1, A_1.X + 1, A_1.Top + 1);
				A_0.DrawPath(pen3, graphicsPath);
				graphicsPath.Dispose();
			}
			linearGradientBrush3.Dispose();
			A_0.SmoothingMode = smoothingMode;
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0001E774 File Offset: 0x0001C974
		private static void a(Graphics A_0, Rectangle A_1, Color A_2, Color A_3)
		{
			int height = A_1.Height;
			int num = (height - 2) / 4;
			Rectangle rect = Rectangle.FromLTRB(A_1.X, A_1.Bottom - 2 - num, A_1.Right, A_1.Bottom);
			int x = rect.X;
			int num2 = rect.Width / 2;
			A_0.SmoothingMode = SmoothingMode.None;
			Brush brush = new SolidBrush(A_2);
			int num3 = 0;
			bool flag = false;
			while (!flag)
			{
				A_0.FillRectangle(brush, rect);
				switch (num3)
				{
				case 0:
					rect.Inflate(-1, 0);
					rect.Y -= num;
					rect.Height += num;
					break;
				case 1:
					rect.Inflate(-num, 0);
					rect.Y -= num;
					rect.Height += num;
					break;
				case 2:
				case 3:
					goto IL_E3;
				case 4:
					flag = true;
					break;
				default:
					goto IL_E3;
				}
				IL_FC:
				num3++;
				continue;
				IL_E3:
				if (rect.Width < num * 2)
				{
					flag = true;
				}
				rect.Inflate(-num, 0);
				goto IL_FC;
			}
			brush.Dispose();
			brush = new SolidBrush(A_3);
			int num4 = 0;
			rect = Rectangle.FromLTRB(A_1.X, A_1.Bottom - 2 - num * 2, A_1.Right, A_1.Bottom);
			Rectangle rect2 = new Rectangle(A_1.X, A_1.Bottom - 1, A_1.Width, 1);
			for (;;)
			{
				rect2.Height += num4;
				rect2.Y -= num4;
				if (rect.Y > rect2.Y)
				{
					break;
				}
				A_0.FillRectangle(brush, rect2);
				if (num4 <= 1)
				{
					A_0.FillRectangle(brush, rect2);
					A_0.FillRectangle(brush, rect2);
				}
				rect2.Inflate(-num4, 0);
				if (num4 == 0)
				{
					num4++;
				}
				else if (num4 == 1)
				{
					num4 = num;
				}
			}
			brush.Dispose();
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x0001E958 File Offset: 0x0001CB58
		private static void a(Graphics A_0, Rectangle A_1, Color A_2)
		{
			Rectangle rect = A_1;
			int num = rect.X + rect.Width / 2;
			A_0.SmoothingMode = SmoothingMode.None;
			Brush brush = new SolidBrush(A_2);
			int num2 = 0;
			bool flag = true;
			while (rect.X + num2 < num)
			{
				rect.Inflate(-num2, 0);
				A_0.FillRectangle(brush, rect);
				if (flag && num2 > 0)
				{
					flag = false;
				}
				else if (num2 < 2)
				{
					num2++;
				}
			}
			brush.Dispose();
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x0001E9C8 File Offset: 0x0001CBC8
		private static void b(Graphics A_0, Rectangle A_1, Color A_2)
		{
			int num = (A_1.Height - 2) / 8;
			Brush brush = new SolidBrush(A_2);
			Rectangle rect = A_1;
			while (rect.Height > 0)
			{
				A_0.FillRectangle(brush, rect);
				rect.Inflate(0, -num);
			}
			brush.Dispose();
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0001EA10 File Offset: 0x0001CC10
		private static void c(Graphics A_0, Rectangle A_1, Color A_2)
		{
			int num = A_1.Height / 2;
			int num2 = (num - 2) / 4;
			Rectangle rect = Rectangle.FromLTRB(A_1.X + 2, A_1.Top, A_1.Right - 2, A_1.Top + 2 + num2);
			int x = rect.X;
			int num3 = rect.Width / 2;
			A_0.SmoothingMode = SmoothingMode.None;
			Brush brush = new SolidBrush(A_2);
			A_0.FillRectangle(brush, rect);
			rect.Height -= num2;
			A_0.FillRectangle(brush, rect);
			rect.Height--;
			A_0.FillRectangle(brush, rect);
			brush.Dispose();
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0001EAB4 File Offset: 0x0001CCB4
		internal static void b(Graphics A_0, Rectangle A_1, JNSDG A_2, bool A_3, bool A_4)
		{
			Color color;
			Color color2;
			Color color3;
			Color color4;
			Color a_;
			Color a_2;
			Color color5;
			Color color6;
			Color color7;
			Color a_3;
			Color a_4;
			Color a_5;
			if (A_3)
			{
				color = A_2.dP;
				color2 = A_2.dQ;
				color3 = A_2.dR;
				color4 = A_2.dJ;
				a_ = A_2.dS;
				a_2 = A_2.dT;
				color5 = A_2.dN;
				color6 = A_2.dO;
				color7 = A_2.dI;
				a_3 = A_2.dK;
				a_4 = A_2.dL;
				a_5 = A_2.dM;
			}
			else
			{
				if (!A_4)
				{
					return;
				}
				color = A_2.eb;
				color2 = A_2.ec;
				color3 = A_2.ed;
				color4 = A_2.dV;
				a_ = A_2.ee;
				a_2 = A_2.ef;
				color5 = A_2.dZ;
				color6 = A_2.ea;
				color7 = A_2.dU;
				a_3 = A_2.dW;
				a_4 = A_2.dX;
				a_5 = A_2.dY;
			}
			SmoothingMode smoothingMode = A_0.SmoothingMode;
			A_0.SmoothingMode = SmoothingMode.None;
			Brush brush = new SolidBrush(color7);
			Rectangle rectangle = A_1;
			rectangle.Inflate(-1, -1);
			A_0.FillRectangle(brush, rectangle);
			brush.Dispose();
			int top = A_1.Y + A_1.Height / 2;
			rectangle = Rectangle.FromLTRB(A_1.X + 1, top, A_1.Right - 1, A_1.Bottom - 1);
			brush = new SolidBrush(color4);
			A_0.FillRectangle(brush, rectangle);
			brush.Dispose();
			JNSBL.a(A_0, Rectangle.Inflate(A_1, -2, -2), a_);
			JNSBL.b(A_0, Rectangle.Inflate(A_1, -2, -2), a_2);
			JNSBL.c(A_0, Rectangle.Inflate(A_1, 1, -2), a_5);
			rectangle.Height--;
			JNSBL.a(A_0, rectangle, a_3, a_4);
			Rectangle rect = Rectangle.Inflate(A_1, -1, -1);
			rect.Y--;
			rect.Height++;
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, color5, color6, LinearGradientMode.Vertical);
			linearGradientBrush.SetSigmaBellShape(0.5f);
			Rectangle rect2 = Rectangle.Inflate(A_1, -1, -1);
			using (Pen pen = new Pen(linearGradientBrush))
			{
				rect2.Width--;
				rect2.Height--;
				A_0.DrawRectangle(pen, rect2);
			}
			linearGradientBrush.Dispose();
			int height = A_1.Height + 1;
			rect = new Rectangle(A_1.X, A_1.Top - 1, A_1.Width, height);
			LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(rect, color, color3, LinearGradientMode.Vertical);
			linearGradientBrush2.InterpolationColors = new ColorBlend(4)
			{
				Colors = new Color[]
				{
					color,
					color2,
					color2,
					color3
				},
				Positions = new float[]
				{
					0f,
					0.5f,
					0.63f,
					1f
				}
			};
			A_0.SmoothingMode = SmoothingMode.AntiAlias;
			using (Pen pen2 = new Pen(linearGradientBrush2))
			{
				GraphicsPath graphicsPath = new GraphicsPath();
				graphicsPath.AddLine(A_1.X + 1, A_1.Top, A_1.Right - 2, A_1.Top);
				graphicsPath.AddLine(A_1.Right - 2, A_1.Top, A_1.Right - 2, A_1.Top + 1);
				graphicsPath.AddLine(A_1.Right - 1, A_1.Top + 1, A_1.Right - 1, A_1.Bottom - 2);
				graphicsPath.AddLine(A_1.Right - 1, A_1.Bottom - 2, A_1.Right - 2, A_1.Bottom - 2);
				graphicsPath.AddLine(A_1.Right - 2, A_1.Bottom - 1, A_1.X + 1, A_1.Bottom - 1);
				graphicsPath.AddLine(A_1.X + 1, A_1.Bottom - 1, A_1.X + 1, A_1.Bottom - 2);
				graphicsPath.AddLine(A_1.X, A_1.Bottom - 2, A_1.X, A_1.Y + 1);
				graphicsPath.AddLine(A_1.X, A_1.Top + 1, A_1.X + 1, A_1.Top + 1);
				A_0.DrawPath(pen2, graphicsPath);
				graphicsPath.Dispose();
			}
			linearGradientBrush2.Dispose();
			A_0.SmoothingMode = smoothingMode;
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x0001EF5C File Offset: 0x0001D15C
		internal static void a(Graphics A_0, Rectangle A_1, JNSDG A_2, bool A_3, bool A_4, bool A_5)
		{
			if (A_4)
			{
				JNSBL.a(A_0, A_1, A_2.cw, A_2.cx, A_2.cy, A_2.cz);
				return;
			}
			if (A_5)
			{
				JNSBL.a(A_0, A_1, A_2.cA, A_2.cB, A_2.cC, A_2.cD);
				return;
			}
			if (A_3)
			{
				JNSBL.a(A_0, A_1, A_2.cp, A_2.cq, A_2.cr, A_2.cs);
				return;
			}
			JNSBL.a(A_0, A_1, A_2.ct, A_2.cu, A_2.cv, A_2.cs);
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x0001EFF4 File Offset: 0x0001D1F4
		private static void a(Graphics A_0, Rectangle A_1, Color A_2, Color A_3, Color A_4, Color A_5)
		{
			int num = A_1.Width - 16;
			if (num < 9)
			{
				num = 9;
			}
			int num2 = num * 2 / 3 + 1;
			num = num2 + num2 / 2;
			int num3 = num2 + 2;
			int num4 = A_1.X + (A_1.Width - num2) / 2 - 1;
			Rectangle a_ = new Rectangle(num4, A_1.Y + (A_1.Height - num3) / 2 + num3 / 8, num2, num3);
			Region region = new Region(A_1);
			region.Exclude(new Rectangle(a_.X, a_.Y + 1, a_.Width - 1, a_.Height));
			Region clip = A_0.Clip;
			A_0.Clip = region;
			JNSBL.a(A_0, new Rectangle(num4 + num2 / 2, A_1.Y + (A_1.Height - num3) / 2 - num3 / 8, num, num3), num2, num3, A_2, A_3, A_4, A_5);
			A_0.Clip = clip;
			JNSBL.a(A_0, a_, num2, num3, A_2, A_3, A_4, A_5);
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x0001F0EC File Offset: 0x0001D2EC
		private static void a(Graphics A_0, Rectangle A_1, int A_2, int A_3, Color A_4, Color A_5, Color A_6, Color A_7)
		{
			A_3--;
			int[] array = new int[5];
			int num = 8;
			if (A_3 < num)
			{
				num = 6;
			}
			int num2 = A_3 / num;
			int i = A_3 % num;
			array[0] = num2;
			if (num == 6)
			{
				array[1] = num2;
				array[2] = num2 * 2;
			}
			else
			{
				array[1] = num2 * 2;
				array[2] = num2 * 3;
			}
			array[3] = num2;
			array[4] = num2;
			int num3 = 0;
			while (i > 0)
			{
				int num4 = num2;
				if (num4 > i)
				{
					num4 = i;
				}
				switch (num3)
				{
				case 0:
				case 3:
				case 5:
					array[2] += num4;
					break;
				case 1:
				case 4:
					array[1] += num4;
					break;
				case 2:
					array[3] += num4;
					break;
				case 6:
					array[0] += num4;
					break;
				case 7:
					array[4] += num4;
					break;
				}
				i -= num4;
				num3++;
			}
			Rectangle rect = new Rectangle(A_1.X, A_1.Y + 1 + array[0], A_2, array[1] + array[2] + array[3]);
			Rectangle rect2 = new Rectangle(rect.X + array[3], rect.Y + array[1], A_2 - array[3] * 2, array[2]);
			Region region = new Region(rect);
			region.Exclude(rect2);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rect, 0, 1), A_5, A_6, LinearGradientMode.Vertical);
			A_0.FillRegion(linearGradientBrush, region);
			region.Dispose();
			linearGradientBrush.Dispose();
			Brush brush;
			if (!A_7.IsEmpty && array[4] > 0)
			{
				brush = new SolidBrush(A_7);
				rect = new Rectangle(rect.X, rect.Bottom, rect.Width, array[4]);
				A_0.FillRectangle(brush, rect);
				rect = new Rectangle(rect2.X, rect2.Y, rect2.Width, array[4]);
				A_0.FillRectangle(brush, rect);
				brush.Dispose();
			}
			rect = new Rectangle(A_1.X, A_1.Y + 1, A_2, array[0]);
			brush = new SolidBrush(A_4);
			A_0.FillRectangle(brush, rect);
			brush.Dispose();
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x0001F334 File Offset: 0x0001D534
		internal static void b(Graphics A_0, Rectangle A_1, JNSDG A_2, bool A_3, bool A_4, bool A_5)
		{
			Color a_ = Color.Empty;
			Color a_2 = Color.Empty;
			if (A_4)
			{
				a_ = A_2.cx;
				a_2 = A_2.cy;
			}
			else if (A_5)
			{
				a_ = A_2.cB;
				a_2 = A_2.cC;
			}
			else if (A_3)
			{
				a_ = A_2.cq;
				a_2 = A_2.cr;
			}
			else
			{
				a_ = A_2.cu;
				a_2 = A_2.cv;
			}
			Image image = JNSDL.a(JNSDD.c());
			if (image != null)
			{
				JNSDL.a(A_0, image, A_1, Color.Black, Color.FromArgb(0, 0, 128), a_, a_2);
			}
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x0001F3C0 File Offset: 0x0001D5C0
		internal static void c(Graphics A_0, Rectangle A_1, JNSDG A_2, bool A_3, bool A_4, bool A_5)
		{
			if (A_4)
			{
				JNSBL.a(A_0, A_1, A_1.Height - 16, A_2.cw, A_2.cx, A_2.cy, A_2.cz);
				return;
			}
			if (A_5)
			{
				JNSBL.a(A_0, A_1, A_1.Height - 16, A_2.cA, A_2.cB, A_2.cC, A_2.cD);
				return;
			}
			if (A_3)
			{
				JNSBL.a(A_0, A_1, A_1.Height - 16, A_2.cp, A_2.cq, A_2.cr, A_2.cs);
				return;
			}
			JNSBL.a(A_0, A_1, A_1.Height - 16, A_2.ct, A_2.cu, A_2.cv, A_2.cs);
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0001F480 File Offset: 0x0001D680
		private static void a(Graphics A_0, Rectangle A_1, int A_2, Color A_3, Color A_4, Color A_5, Color A_6)
		{
			bool flag = false;
			if (A_2 < 11)
			{
				A_2 = 11;
				flag = true;
			}
			int num = A_2 / 11;
			int[] array = new int[11];
			int i = A_2 % 11;
			for (int j = 0; j < 11; j++)
			{
				array[j] = num;
			}
			int num2 = 0;
			float num3 = 2f;
			int num4 = num;
			int num5 = num;
			if (i >= 8)
			{
				num3 = 5f;
				num4 = num * 2;
				num5 = num * 2;
			}
			else if (i >= 5)
			{
				num3 = 4f;
			}
			else if (i >= 3)
			{
				num3 = 3f;
			}
			else if (i == 0)
			{
			}
			float num6 = num3 + 1f;
			while (i > 0)
			{
				int num7 = num;
				if (num7 > i)
				{
					num7 = i;
				}
				switch (num2)
				{
				case 0:
					array[4] += num7;
					break;
				case 1:
					array[6] += num7;
					break;
				case 2:
					array[3] += num7;
					break;
				case 3:
					array[9] += num7;
					break;
				case 4:
					array[0] += num7;
					break;
				case 5:
					array[10] += num7;
					break;
				case 6:
					array[1] += num7;
					break;
				case 7:
					array[8] += num7;
					break;
				case 8:
					array[2] += num7;
					break;
				case 9:
					array[7] += num7;
					break;
				case 10:
					array[5] += num7;
					break;
				}
				i -= num7;
				num2++;
			}
			num3 *= (float)num;
			num6 *= (float)num;
			Rectangle rect = new Rectangle(A_1.X, A_1.Y + (A_1.Height - A_2) / 2, A_1.Width, A_2);
			LinearGradientBrush brush = new LinearGradientBrush(rect, A_4, A_5, LinearGradientMode.Vertical);
			Brush brush2 = new SolidBrush(A_3);
			int num8 = A_2 + num * 7;
			int num9 = A_1.X + (A_1.Width - num8) / 2;
			int num10 = A_1.Y + A_1.Height / 2 - array[4] - num;
			num9 = A_1.X + A_1.Width / 2;
			int num11 = num9 - num + num5;
			num10++;
			int num12 = 3;
			if (flag)
			{
				num12 = 2;
			}
			for (int k = num12; k >= 0; k--)
			{
				num10 -= array[k];
				if (k == 0)
				{
					A_0.FillRectangle(brush2, (float)num9 - num6 + (float)num, (float)num10, num6, (float)array[k]);
					A_0.FillRectangle(brush2, (float)num11, (float)num10, num6, (float)array[k]);
				}
				else
				{
					A_0.FillRectangle(brush2, num9, num10, num, array[k]);
					A_0.FillRectangle(brush2, num11, num10, num, array[k]);
					A_0.FillRectangle(brush, (float)num9 - num3, (float)num10, num3, (float)array[k]);
					A_0.FillRectangle(brush, (float)(num11 + num), (float)num10, num3, (float)array[k]);
					if (k == 2)
					{
						num9 -= num4;
						num11 += num4;
					}
					else
					{
						num9 -= num;
						num11 += num;
					}
				}
			}
			num9 = A_1.X + A_1.Width / 2;
			num11 = num9;
			num10 = A_1.Y + A_1.Height / 2 - array[4] - num;
			num10++;
			A_0.FillRectangle(brush, (float)num9 - num3 + (float)num, (float)num10, (num3 - (float)num) * 2f + (float)num5, (float)(array[4] + array[5]));
			num10 += array[4] + array[5];
			brush2.Dispose();
			brush2 = new SolidBrush(A_6);
			num3 += (float)num;
			num9 += num;
			num11 = num11 + num5 - num * 2;
			num12 = 6;
			if (flag)
			{
				num12 = 7;
			}
			for (int l = num12; l < 10; l++)
			{
				A_0.FillRectangle(brush2, num9, num10, num, array[l]);
				A_0.FillRectangle(brush2, num11, num10, num, array[l]);
				if (l == 9)
				{
					A_0.FillRectangle(brush, (float)num9 - num6, (float)num10, num6, (float)array[l]);
					A_0.FillRectangle(brush, (float)(num11 + num), (float)num10, num6, (float)array[l]);
				}
				else
				{
					A_0.FillRectangle(brush, (float)num9 - num3, (float)num10, num3, (float)array[l]);
					A_0.FillRectangle(brush, (float)(num11 + num), (float)num10, num3, (float)array[l]);
					if (l == 7)
					{
						num9 -= num4;
						num11 += num4;
					}
					else
					{
						num9 -= num;
						num11 += num;
					}
				}
				num10 += array[l];
			}
			num6 += (float)num;
			A_0.FillRectangle(brush2, (float)num9 - num6, (float)num10, num6, (float)array[10]);
			A_0.FillRectangle(brush2, (float)(num11 + num), (float)num10, num6, (float)array[10]);
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0001F9B4 File Offset: 0x0001DBB4
		internal static void a(Graphics A_0, Rectangle A_1, JNSDG A_2, bool A_3, bool A_4, bool A_5, bool A_6)
		{
			if (A_4)
			{
				JNSBL.b(A_0, A_1, A_1.Width - 18, A_2.cw, A_2.cx, A_2.cy, A_2.cz);
				return;
			}
			if (A_5)
			{
				JNSBL.b(A_0, A_1, A_1.Width - 18, A_2.cA, A_2.cB, A_2.cC, A_2.cD);
				return;
			}
			if (A_3 && A_6)
			{
				JNSBL.b(A_0, A_1, A_1.Width - 18, A_2.cp, A_2.cq, A_2.cr, A_2.cs);
				return;
			}
			JNSBL.b(A_0, A_1, A_1.Width - 18, A_2.ct, A_2.cu, A_2.cv, A_2.cs);
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x0001FA78 File Offset: 0x0001DC78
		private static void b(Graphics A_0, Rectangle A_1, int A_2, Color A_3, Color A_4, Color A_5, Color A_6)
		{
			Rectangle rect = new Rectangle(A_1.X + (A_1.Width - A_2) / 2, A_1.Bottom - (A_1.Height - A_2) / 2 - A_2 / 6, A_2, A_2 / 6);
			if (rect.Height == 0)
			{
				rect.Height = 1;
			}
			Brush brush = new LinearGradientBrush(Rectangle.Inflate(rect, 1, 1), A_4, A_5, 90f);
			A_0.FillRectangle(brush, rect);
			brush.Dispose();
			Pen pen = new Pen(A_3);
			A_0.DrawLine(pen, rect.X, rect.Y - 1, rect.Right - 1, rect.Y - 1);
			pen.Dispose();
			pen = new Pen(A_6);
			A_0.DrawLine(pen, rect.X, rect.Bottom, rect.Right - 1, rect.Bottom);
			pen.Dispose();
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0001FB5C File Offset: 0x0001DD5C
		internal static void b(Graphics A_0, Rectangle A_1, JNSDG A_2, bool A_3, bool A_4, bool A_5, bool A_6)
		{
			if (A_4)
			{
				JNSBL.b(A_0, A_1, A_2.cw, A_2.cx, A_2.cy, A_2.cz);
				return;
			}
			if (A_5)
			{
				JNSBL.b(A_0, A_1, A_2.cA, A_2.cB, A_2.cC, A_2.cD);
				return;
			}
			if (A_3 && A_6)
			{
				JNSBL.b(A_0, A_1, A_2.cp, A_2.cq, A_2.cr, A_2.cs);
				return;
			}
			JNSBL.b(A_0, A_1, A_2.ct, A_2.cu, A_2.cv, A_2.cs);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0001FBF8 File Offset: 0x0001DDF8
		private static void b(Graphics A_0, Rectangle A_1, Color A_2, Color A_3, Color A_4, Color A_5)
		{
			int num = A_1.Width - 16;
			if (num < 7)
			{
				num = 7;
			}
			int num2 = num;
			JNSBL.a(A_0, new Rectangle(A_1.X + 8, A_1.Y + (A_1.Height - num2) / 2, num, num2), num, num2, A_2, A_3, A_4, A_5);
		}
	}
}
