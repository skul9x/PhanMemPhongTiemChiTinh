using System;
using System.Collections;
using System.IO;
using System.Text;
using Aspose.Words.NS013;
using Aspose.Words.NS041;

namespace Aspose.Words.NS005
{
	// Token: 0x020000CC RID: 204
	internal class c000047
	{
		// Token: 0x060008B3 RID: 2227 RVA: 0x00021A14 File Offset: 0x0001FC14
		internal c000047(c0001f5 fs)
		{
			this.f00009b = fs;
			this.f00009c = fs.p00016e.m000605("\u0006DataSpaces");
			this.m000084();
			this.m000088();
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x00021A48 File Offset: 0x0001FC48
		internal bool m00007f()
		{
			if (this.f00009d.Count != 1)
			{
				return false;
			}
			c000045 c = (c000045)this.f00009d[0];
			return !(c.f000095 != "StrongEncryptionDataSpace") && c.f000096.Count == 1 && !((string)c.f000096[0] != "EncryptedPackage");
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x00021ABC File Offset: 0x0001FCBC
		internal MemoryStream m000080(string p0)
		{
			this.m000082();
			BinaryReader binaryReader = new BinaryReader(this.f00009b.p00016e.m000603("EncryptionInfo"));
			int num = binaryReader.ReadInt32();
			int num2 = num;
			switch (num2)
			{
			case 131075:
			case 131076:
				return this.m000081(binaryReader, p0);
			default:
				switch (num2)
				{
				case 196611:
				case 196612:
					throw new UnsupportedFileFormatException("The document is encrypted using the Extensible Encryption and this is not currently supported.");
				default:
					if (num2 != 262148)
					{
						throw new InvalidOperationException("Unexpected encryption version.");
					}
					throw new UnsupportedFileFormatException("The document is encrypted using the Agile Encryption and this is not currently supported.");
				}
				break;
			}
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x00021B50 File Offset: 0x0001FD50
		private MemoryStream m000081(BinaryReader p0, string p1)
		{
			p0.ReadInt32();
			c000043 header = new c000043(p0);
			c00000e verifier = new c00000e(p0, true);
			c000026 c = new c000026(header, verifier);
			c.m000034(p1);
			MemoryStream memoryStream = new MemoryStream();
			c.m000023(this.f00009b.p00016e.m000603("EncryptedPackage"), memoryStream);
			return memoryStream;
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x00021BA8 File Offset: 0x0001FDA8
		private void m000082()
		{
			string[] array = this.m000083("StrongEncryptionDataSpace");
			if (array.Length != 1 || array[0] != "StrongEncryptionTransform")
			{
				throw new InvalidOperationException("Unexpected transform references.");
			}
			c0001b9 c0001b = this.f00009c.m000605("TransformInfo");
			c0001b9 c0001b2 = c0001b.m000605(array[0]);
			BinaryReader binaryReader = new BinaryReader(c0001b2.m000603("\u0006Primary"));
			binaryReader.ReadInt32();
			int num = binaryReader.ReadInt32();
			if (num != 1)
			{
				throw new InvalidOperationException("Unexpected transform type.");
			}
			string a = c000047.m000086(binaryReader);
			if (a != "{FF9A3F03-56EF-4613-BDD5-5A41C1D07246}")
			{
				throw new InvalidOperationException("Unexpected transform id.");
			}
			string a2 = c000047.m000086(binaryReader);
			if (a2 != "Microsoft.Container.EncryptionTransform")
			{
				throw new InvalidOperationException("Unexpected transform name.");
			}
			c000047.m000085(binaryReader);
			binaryReader.ReadInt32();
			c000047.m000087(binaryReader);
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x00021C84 File Offset: 0x0001FE84
		private string[] m000083(string p0)
		{
			c0001b9 c0001b = this.f00009c.m000605("DataSpaceInfo");
			BinaryReader binaryReader = new BinaryReader(c0001b.m000603(p0));
			int num = binaryReader.ReadInt32();
			if (num != 8)
			{
				throw new InvalidOperationException("Unexpected header length.");
			}
			int num2 = binaryReader.ReadInt32();
			string[] array = new string[num2];
			for (int i = 0; i < num2; i++)
			{
				array[i] = c000047.m000086(binaryReader);
			}
			return array;
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x00021CF4 File Offset: 0x0001FEF4
		private void m000084()
		{
			BinaryReader p = new BinaryReader(this.f00009c.m000603("Version"));
			if (c000047.m000086(p) != "Microsoft.Container.DataSpaces")
			{
				throw new InvalidOperationException("Unexpected FeatureIdentifier.");
			}
			c000047.m000085(p);
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x00021D3C File Offset: 0x0001FF3C
		private static void m000085(BinaryReader p0)
		{
			int num = p0.ReadInt32();
			if (num != 1)
			{
				throw new InvalidOperationException("Unexpected reader version.");
			}
			int num2 = p0.ReadInt32();
			if (num2 != 1)
			{
				throw new InvalidOperationException("Unexpected updated version.");
			}
			int num3 = p0.ReadInt32();
			if (num3 != 1)
			{
				throw new InvalidOperationException("Unexpected writer version.");
			}
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x00021D8C File Offset: 0x0001FF8C
		private static string m000086(BinaryReader p0)
		{
			int count = p0.ReadInt32();
			byte[] bytes = p0.ReadBytes(count);
			c0001c3.m000642(p0.BaseStream, 4);
			return Encoding.Unicode.GetString(bytes);
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x00021DC0 File Offset: 0x0001FFC0
		private static string m000087(BinaryReader p0)
		{
			int count = p0.ReadInt32();
			byte[] bytes = p0.ReadBytes(count);
			c0001c3.m000642(p0.BaseStream, 4);
			return Encoding.UTF8.GetString(bytes);
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x00021DF4 File Offset: 0x0001FFF4
		private void m000088()
		{
			BinaryReader binaryReader = new BinaryReader(this.f00009c.m000603("DataSpaceMap"));
			int num = binaryReader.ReadInt32();
			if (num != 8)
			{
				throw new InvalidOperationException("Unexpected header length.");
			}
			this.f00009d = new ArrayList();
			int num2 = binaryReader.ReadInt32();
			for (int i = 0; i < num2; i++)
			{
				c000045 value = c000047.m000089(binaryReader);
				this.f00009d.Add(value);
			}
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x00021E64 File Offset: 0x00020064
		private static c000045 m000089(BinaryReader p0)
		{
			c000045 c = new c000045();
			p0.ReadInt32();
			int num = p0.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				p0.ReadInt32();
				string value = c000047.m000086(p0);
				c.f000096.Add(value);
			}
			c.f000095 = c000047.m000086(p0);
			return c;
		}

		// Token: 0x040007C4 RID: 1988
		private readonly c0001f5 f00009b;

		// Token: 0x040007C5 RID: 1989
		private readonly c0001b9 f00009c;

		// Token: 0x040007C6 RID: 1990
		private ArrayList f00009d;
	}
}
