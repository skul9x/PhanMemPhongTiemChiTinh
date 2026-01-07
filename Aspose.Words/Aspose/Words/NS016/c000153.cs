using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS038;

namespace Aspose.Words.NS016
{
	// Token: 0x02000255 RID: 597
	internal class c000153
	{
		// Token: 0x06001405 RID: 5125 RVA: 0x00051A7C File Offset: 0x0004FC7C
		internal c000153(string fileName, i00021a subsidaryContentPartHandler, string exportImagesFolder, string exportImagesFolderAlias, bool storeRemoteImages, string messageWhenNoImageFolder)
		{
			this.f0006e7 = subsidaryContentPartHandler;
			this.f0006e8 = messageWhenNoImageFolder;
			if (this.f0006e7 != null)
			{
				this.f0006e9 = string.Empty;
				this.f0006ea = string.Empty;
				this.f0006ec = "image";
			}
			else
			{
				bool flag = c0001c3.m00064e(fileName);
				bool flag2 = c0001c3.m00064e(exportImagesFolder);
				bool flag3 = c0001c3.m00064e(exportImagesFolderAlias);
				this.f0006e9 = (flag2 ? exportImagesFolder : (flag ? Path.GetDirectoryName(fileName) : string.Empty));
				this.f0006ea = (flag3 ? exportImagesFolderAlias : (flag2 ? exportImagesFolder : string.Empty));
				this.f0006ea = c000153.f0006f1.Replace(this.f0006ea, string.Empty);
				this.f0006ec = (flag ? Path.GetFileNameWithoutExtension(fileName) : string.Format(string.Intern("Aspose.Words.{0}"), Guid.NewGuid()));
			}
			this.f0006eb = storeRemoteImages;
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x00051B84 File Offset: 0x0004FD84
		internal string m0003ec(Shape p0, c000152 p1, SizeF p2, Color p3)
		{
			string key = this.m0003ed(p0, p1, p2, p3);
			string text = (string)this.f0006ee[key];
			if (c0001c3.m00064e(text))
			{
				return text;
			}
			ImageData imageData = p0.ImageData;
			if (imageData.p0002e3)
			{
				text = this.m0003ee(p0, imageData.ImageBytes, p1, p2, p3);
			}
			else
			{
				string sourceFullName = imageData.SourceFullName;
				bool flag = c0001c4.m00066d(sourceFullName);
				if (!this.f0006eb && flag)
				{
					text = sourceFullName;
				}
				else
				{
					try
					{
						using (Stream stream = flag ? c0001c4.m000676(sourceFullName) : File.OpenRead(p0.m000c30().m001405(sourceFullName)))
						{
							byte[] array = new byte[stream.Length];
							stream.Read(array, 0, array.Length);
							text = this.m0003ee(p0, array, p1, p2, p3);
						}
					}
					catch (Exception)
					{
						text = this.m0003f1(p0, p1.f0006e5);
					}
				}
			}
			this.f0006ee.Add(key, text);
			return text;
		}

		// Token: 0x06001408 RID: 5128 RVA: 0x00051C94 File Offset: 0x0004FE94
		private string m0003ed(Shape p0, c000152 p1, SizeF p2, Color p3)
		{
			if (this.f0006f0 == null)
			{
				this.f0006f0 = new StringBuilder(1024);
			}
			else
			{
				this.f0006f0.Length = 0;
			}
			ImageData imageData = p0.ImageData;
			Fill fill = p0.Fill;
			byte[] imageBytes = imageData.ImageBytes;
			this.f0006f0.AppendFormat("{0} {1} {2} {3} {4}", new object[]
			{
				(imageBytes != null) ? imageBytes.GetHashCode() : imageData.SourceFullName,
				imageData.CropLeft,
				imageData.CropRight,
				imageData.CropTop,
				imageData.CropBottom
			});
			if (fill.On)
			{
				this.f0006f0.AppendFormat(" {{{0} {1}}}", fill.p0002db, fill.Color);
			}
			else
			{
				this.f0006f0.AppendFormat("{{{0}}}", p3);
			}
			this.f0006f0.AppendFormat(" {0} {1} {2} {3} {4}", new object[]
			{
				p1.f0006e2,
				p1.f0006e4,
				p1.f0006e3,
				p2.Width,
				p2.Height
			});
			return this.f0006f0.ToString();
		}

		// Token: 0x06001409 RID: 5129 RVA: 0x00051E04 File Offset: 0x00050004
		private string m0003ee(Shape p0, byte[] p1, c000152 p2, SizeF p3, Color p4)
		{
			enum0002b8 enum0002b = c0001c1.m000607(p1);
			bool flag = enum0002b == enum0002b8.f000b99 || enum0002b == enum0002b8.f000741;
			if (!flag && enum0002b != enum0002b8.f000b9e && enum0002b != enum0002b8.f000b9c && enum0002b != enum0002b8.f000b9b)
			{
				return this.m0003f1(p0, p2.f0006e5);
			}
			c000202 c = c0001c1.m00060e(p1, enum0002b);
			int num = Math.Max(c00026e.m0007f7((double)p3.Width, (double)p2.f0006e4), 1);
			int num2 = Math.Max(c00026e.m0007f7((double)p3.Height, (double)p2.f0006e4), 1);
			Fill fill = p0.Fill;
			bool flag2 = fill.On && fill.p0002db == enum0001a9.f0008e8;
			ImageData imageData = p0.ImageData;
			double cropLeft = imageData.CropLeft;
			double cropRight = imageData.CropRight;
			double cropTop = imageData.CropTop;
			double cropBottom = imageData.CropBottom;
			if ((flag && !p2.f0006e2) || (!flag && !flag2 && cropLeft == 0.0 && cropRight == 0.0 && cropTop == 0.0 && cropBottom == 0.0 && (!p2.f0006e3 || (c.p0000e9 == num && c.p0000b3 == num2))))
			{
				return this.m0003f0(p0, true, p1, enum0002b, p2.f0006e5);
			}
			Color color;
			if (flag2)
			{
				color = fill.Color;
			}
			else if (cropLeft < 0.0 || cropRight < 0.0 || cropTop < 0.0 || cropBottom < 0.0)
			{
				color = ((!p4.IsEmpty) ? p4 : Color.White);
			}
			else
			{
				color = Color.Empty;
			}
			enum0002b8 p5 = flag ? enum0002b8.f000b9b : enum0002b;
			ImageFormat imageFormat = c0001c1.m00060d(p5);
			string text = c0001c1.m00060a(p5);
			PointF pointF = new PointF((float)p2.f0006e4, (float)p2.f0006e4);
			string text2 = this.m0003f2(text);
			string text3 = Path.Combine(this.f0006e9, text2);
			if (this.f0006e7 != null)
			{
				string contentType = "image/" + text;
				c00014e transform = new c00014e(p1, c, cropLeft, cropRight, cropTop, cropBottom, pointF, num, num2, color);
				this.f0006e7.m000704(new c000149(contentType, text2, imageFormat, transform));
			}
			else
			{
				Stream stream = null;
				bool flag3 = false;
				if (p2.f0006e5 != null)
				{
					ExportImageSavingEventArgs exportImageSavingEventArgs = new ExportImageSavingEventArgs(p0, true, text2);
					p2.f0006e5(p0.Document, exportImageSavingEventArgs);
					text2 = exportImageSavingEventArgs.ImageFileName;
					text3 = Path.Combine(this.f0006e9, text2);
					stream = exportImageSavingEventArgs.ImageStream;
					flag3 = exportImageSavingEventArgs.KeepImageStreamOpen;
				}
				using (Image image = c00014e.m0003eb(p1, c, cropLeft, cropRight, cropTop, cropBottom, pointF, num, num2, color))
				{
					if (stream != null)
					{
						c000153.m0003ef(image, stream, imageFormat);
						if (!flag3)
						{
							stream.Close();
						}
					}
					else
					{
						this.m0003f4();
						using (FileStream fileStream = File.Create(text3))
						{
							c000153.m0003ef(image, fileStream, imageFormat);
						}
					}
				}
			}
			return text3;
		}

		// Token: 0x0600140A RID: 5130 RVA: 0x0005211C File Offset: 0x0005031C
		internal static void m0003ef(Image p0, Stream p1, ImageFormat p2)
		{
			if (p2 == ImageFormat.Jpeg)
			{
				c00014b.m0003e3(p0, p1, 85);
				return;
			}
			p0.Save(p1, p2);
		}

		// Token: 0x0600140B RID: 5131 RVA: 0x00052138 File Offset: 0x00050338
		private string m0003f0(Shape p0, bool p1, byte[] p2, enum0002b8 p3, ExportImageSavingEventHandler p4)
		{
			string text = (string)this.f0006ee[p2];
			if (!c0001c3.m00064e(text))
			{
				string text2 = c0001c1.m00060a(p3);
				string text3 = this.m0003f2(text2);
				text = Path.Combine(this.f0006e9, text3);
				if (this.f0006e7 != null)
				{
					string contentType = "image/" + text2;
					this.f0006e7.m000704(new c00014a(contentType, text3, p2));
				}
				else
				{
					Stream stream = null;
					bool flag = false;
					if (p4 != null)
					{
						ExportImageSavingEventArgs exportImageSavingEventArgs = new ExportImageSavingEventArgs(p0, p1, text3);
						p4(p0.Document, exportImageSavingEventArgs);
						text3 = exportImageSavingEventArgs.ImageFileName;
						text = Path.Combine(this.f0006e9, text3);
						stream = exportImageSavingEventArgs.ImageStream;
						flag = exportImageSavingEventArgs.KeepImageStreamOpen;
					}
					if (stream != null)
					{
						stream.Write(p2, 0, p2.Length);
						if (!flag)
						{
							stream.Close();
						}
					}
					else
					{
						this.m0003f4();
						using (Stream stream2 = File.Open(text, FileMode.Create))
						{
							stream2.Write(p2, 0, p2.Length);
						}
					}
					this.f0006ee[p2] = text;
				}
			}
			return text;
		}

		// Token: 0x0600140C RID: 5132 RVA: 0x0005225C File Offset: 0x0005045C
		private string m0003f1(Shape p0, ExportImageSavingEventHandler p1)
		{
			if (!c0001c3.m00064e(this.f0006ef))
			{
				byte[] array = c0001c3.m00064a();
				enum0002b8 p2 = c0001c1.m000607(array);
				this.f0006ef = this.m0003f0(p0, false, array, p2, p1);
			}
			return this.f0006ef;
		}

		// Token: 0x0600140D RID: 5133 RVA: 0x0005229C File Offset: 0x0005049C
		private string m0003f2(string p0)
		{
			return string.Format("{0}.{1:000}.{2}", this.f0006ec, ++this.f0006ed, p0);
		}

		// Token: 0x0600140E RID: 5134 RVA: 0x000522D0 File Offset: 0x000504D0
		internal string m0003f3(string p0)
		{
			if (c0001c4.m00066d(p0))
			{
				return p0;
			}
			return c0001c4.m000673(this.f0006ea, Path.GetFileName(p0));
		}

		// Token: 0x0600140F RID: 5135 RVA: 0x000522F0 File Offset: 0x000504F0
		private void m0003f4()
		{
			if (!c0001c3.m00064e(this.f0006e9))
			{
				throw new InvalidOperationException(this.f0006e8);
			}
		}

		// Token: 0x040014D3 RID: 5331
		private const int f0006e6 = 85;

		// Token: 0x040014D4 RID: 5332
		private readonly i00021a f0006e7;

		// Token: 0x040014D5 RID: 5333
		private readonly string f0006e8;

		// Token: 0x040014D6 RID: 5334
		private readonly string f0006e9;

		// Token: 0x040014D7 RID: 5335
		private readonly string f0006ea;

		// Token: 0x040014D8 RID: 5336
		private readonly bool f0006eb;

		// Token: 0x040014D9 RID: 5337
		private readonly string f0006ec;

		// Token: 0x040014DA RID: 5338
		private int f0006ed;

		// Token: 0x040014DB RID: 5339
		private readonly Hashtable f0006ee = new Hashtable();

		// Token: 0x040014DC RID: 5340
		private string f0006ef;

		// Token: 0x040014DD RID: 5341
		private StringBuilder f0006f0;

		// Token: 0x040014DE RID: 5342
		private static readonly Regex f0006f1 = new Regex("^\\.($|[/\\\\])", RegexOptions.Compiled);
	}
}
