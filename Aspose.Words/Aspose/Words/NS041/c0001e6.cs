using System;
using System.IO;
using System.Text;
using Aspose.Words.NS013;

namespace Aspose.Words.NS041
{
	// Token: 0x020003A3 RID: 931
	internal class c0001e6
	{
		// Token: 0x06002110 RID: 8464 RVA: 0x000AF064 File Offset: 0x000AD264
		internal c0001e6()
		{
			this.f000a77 = enum0001e5.f000740;
			this.f000a78 = enum0001f7.f00009f;
			this.f000a79 = uint.MaxValue;
			this.f000a7a = uint.MaxValue;
			this.f000099 = uint.MaxValue;
			this.f000a7b = Guid.Empty;
		}

		// Token: 0x06002111 RID: 8465 RVA: 0x000AF09C File Offset: 0x000AD29C
		internal c0001e6(string name, bool isRoot, Guid clsid) : this()
		{
			this.f000353 = name;
			this.f000a77 = (isRoot ? enum0001e5.f000a74 : enum0001e5.f000a70);
			this.f000a7b = clsid;
			this.f000a7f = (isRoot ? uint.MaxValue : 0U);
		}

		// Token: 0x06002112 RID: 8466 RVA: 0x000AF0CC File Offset: 0x000AD2CC
		internal c0001e6(string name, enum0001e5 entryType, long size) : this()
		{
			this.f000353 = name;
			this.f000a77 = entryType;
			this.f000a80 = size;
			this.f000a7f = uint.MaxValue;
		}

		// Token: 0x06002113 RID: 8467 RVA: 0x000AF0F0 File Offset: 0x000AD2F0
		internal c0001e6(BinaryReader reader)
		{
			int num = (int)reader.BaseStream.Position;
			byte[] array = reader.ReadBytes(64);
			int num2 = (int)reader.ReadUInt16();
			if (num2 > 0)
			{
				if (num2 > array.Length)
				{
					throw new InvalidOperationException(string.Intern("The structured storage seems to be corrupt."));
				}
				this.f000353 = Encoding.Unicode.GetString(array, 0, num2 - 2);
			}
			else
			{
				this.f000353 = null;
			}
			this.f000a77 = (enum0001e5)reader.ReadByte();
			if (this.f000a77 == enum0001e5.f000740)
			{
				reader.BaseStream.Position = (long)(num + 128);
				return;
			}
			this.f000a78 = (enum0001f7)reader.ReadByte();
			this.f000a79 = reader.ReadUInt32();
			this.f000a7a = reader.ReadUInt32();
			this.f000099 = reader.ReadUInt32();
			this.f000a7b = new Guid(reader.ReadBytes(16));
			this.f000a7c = reader.ReadUInt32();
			this.f000a7d = reader.ReadUInt64();
			this.f000a7e = reader.ReadUInt64();
			this.f000a7f = reader.ReadUInt32();
			this.f000a80 = (long)((ulong)reader.ReadUInt32());
			reader.ReadInt32();
		}

		// Token: 0x06002114 RID: 8468 RVA: 0x000AF20C File Offset: 0x000AD40C
		internal void m000006(BinaryWriter p0)
		{
			byte[] array = new byte[64];
			int num;
			if (c0001c3.m00064e(this.f000353))
			{
				byte[] bytes = Encoding.Unicode.GetBytes(this.f000353);
				if (bytes.Length > 62)
				{
					throw new InvalidOperationException(string.Format(string.Intern("The name '{0}' is too long for writing to structured storage."), this.f000353));
				}
				Array.Copy(bytes, 0, array, 0, bytes.Length);
				num = bytes.Length + 2;
			}
			else
			{
				num = 0;
			}
			p0.Write(array);
			p0.Write((ushort)num);
			p0.Write((byte)this.f000a77);
			p0.Write((byte)this.f000a78);
			p0.Write(this.f000a79);
			p0.Write(this.f000a7a);
			p0.Write(this.f000099);
			p0.Write(this.f000a7b.ToByteArray());
			p0.Write(this.f000a7c);
			p0.Write(this.f000a7d);
			p0.Write(this.f000a7e);
			p0.Write(this.f000a7f);
			p0.Write((uint)this.f000a80);
			p0.Write(0);
		}

		// Token: 0x04001CD6 RID: 7382
		internal const int f0000d5 = 128;

		// Token: 0x04001CD7 RID: 7383
		internal const uint f000a75 = 4294967295U;

		// Token: 0x04001CD8 RID: 7384
		private const int f000a76 = 64;

		// Token: 0x04001CD9 RID: 7385
		private const int f000a55 = 16;

		// Token: 0x04001CDA RID: 7386
		internal string f000353;

		// Token: 0x04001CDB RID: 7387
		internal enum0001e5 f000a77;

		// Token: 0x04001CDC RID: 7388
		internal enum0001f7 f000a78;

		// Token: 0x04001CDD RID: 7389
		internal uint f000a79;

		// Token: 0x04001CDE RID: 7390
		internal uint f000a7a;

		// Token: 0x04001CDF RID: 7391
		internal uint f000099;

		// Token: 0x04001CE0 RID: 7392
		internal Guid f000a7b;

		// Token: 0x04001CE1 RID: 7393
		internal uint f000a7c;

		// Token: 0x04001CE2 RID: 7394
		internal ulong f000a7d;

		// Token: 0x04001CE3 RID: 7395
		internal ulong f000a7e;

		// Token: 0x04001CE4 RID: 7396
		internal uint f000a7f;

		// Token: 0x04001CE5 RID: 7397
		internal long f000a80;

		// Token: 0x04001CE6 RID: 7398
		internal bool f000a81;
	}
}
