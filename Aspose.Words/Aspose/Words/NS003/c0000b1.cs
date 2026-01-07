using System;
using System.IO;
using System.Text;
using Aspose.Words.NS013;

namespace Aspose.Words.NS003
{
	// Token: 0x020000AF RID: 175
	internal class c0000b1
	{
		// Token: 0x0600082E RID: 2094 RVA: 0x0001A1B0 File Offset: 0x000183B0
		internal c0000b1()
		{
			this.f00036d = 42476;
			this.f00036e = enum0000b3.f0004d0;
			this.f0003a6 = 164;
			this.f00036f = 24609;
			this.f000370 = 1033;
			this.f000374 = true;
			this.f00037b = true;
			this.f00037d = 191;
			this.f000384 = true;
			this.f000389 = 14;
			this.f00038a = 22337;
			this.f00038b = 78;
			this.f00038c = (ushort)("6.5.0.0"[0] | "6.5.0.0"[2] << 8);
			this.f00038d = (ushort)("6.5.0.0"[4] | "6.5.0.0"[6] << 8);
			this.f00038e = 1033;
			this.f00038f = 22;
			this.f00039b = (this.f00039e = (this.f0003a1 = 1048575));
			this.f000391 = 51006;
			this.f000392 = 51006;
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x0001A2BC File Offset: 0x000184BC
		internal c0000b1(BinaryReader reader)
		{
			this.m0001aa(reader);
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000830 RID: 2096 RVA: 0x0001A2CC File Offset: 0x000184CC
		internal string p000061
		{
			get
			{
				if (!this.f000378)
				{
					return "0Table";
				}
				return "1Table";
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000831 RID: 2097 RVA: 0x0001A2E4 File Offset: 0x000184E4
		internal bool p000062
		{
			get
			{
				return this.f00036e < enum0000b3.f0004cc;
			}
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x0001A2F0 File Offset: 0x000184F0
		private void m0001aa(BinaryReader p0)
		{
			p0.BaseStream.Position = 0L;
			this.f00036d = p0.ReadUInt16();
			this.f00036e = (enum0000b3)p0.ReadUInt16();
			this.f00036f = p0.ReadUInt16();
			this.f000370 = p0.ReadInt16();
			this.f000371 = p0.ReadInt16();
			byte b = p0.ReadByte();
			this.f000372 = ((b & 1) != 0);
			this.f000373 = ((b & 2) != 0);
			this.f000374 = ((b & 4) != 0);
			this.f000375 = ((b & 8) != 0);
			this.f000376 = (b & 240) >> 4;
			byte b2 = p0.ReadByte();
			this.f000377 = ((b2 & 1) != 0);
			this.f000378 = ((b2 & 2) != 0);
			this.f000379 = ((b2 & 4) != 0);
			this.f00037a = ((b2 & 8) != 0);
			this.f00037b = ((b2 & 16) != 0);
			this.f00037c = ((b2 & 128) != 0);
			this.f00037d = p0.ReadUInt16();
			this.f00037e = p0.ReadInt32();
			this.f00037f = p0.ReadByte();
			byte b3 = p0.ReadByte();
			this.f000380 = ((b3 & 1) != 0);
			this.f000381 = ((b3 & 2) != 0);
			this.f000382 = ((b3 & 4) != 0);
			this.f000383 = ((b3 & 8) != 0);
			this.f000384 = ((b3 & 16) != 0);
			this.f000385 = p0.ReadUInt16();
			this.f000386 = p0.ReadUInt16();
			this.f000387 = p0.ReadInt32();
			this.f000388 = p0.ReadInt32();
			this.f000389 = p0.ReadUInt16();
			this.f00038a = p0.ReadUInt16();
			this.f00038b = p0.ReadUInt16();
			this.f00038c = p0.ReadUInt16();
			this.f00038d = p0.ReadUInt16();
			p0.BaseStream.Seek(18L, SeekOrigin.Current);
			this.f00038e = p0.ReadInt16();
			this.f00038f = p0.ReadUInt16();
			this.f000390 = p0.ReadInt32();
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x0001A518 File Offset: 0x00018718
		internal void m0001ab(BinaryReader p0)
		{
			p0.BaseStream.Position = 68L;
			this.f000391 = p0.ReadInt32();
			this.f000392 = p0.ReadInt32();
			this.f000393 = p0.ReadInt32();
			this.f000394 = p0.ReadInt32();
			this.f000395 = p0.ReadInt32();
			this.f000396 = p0.ReadInt32();
			this.f000397 = p0.ReadInt32();
			this.f000398 = p0.ReadInt32();
			this.f000399 = p0.ReadInt32();
			this.f00039a = p0.ReadInt32();
			this.f00039b = p0.ReadInt32();
			this.f00039c = p0.ReadInt32();
			this.f00039d = p0.ReadInt32();
			this.f00039e = p0.ReadInt32();
			this.f00039f = p0.ReadInt32();
			this.f0003a0 = p0.ReadInt32();
			this.f0003a1 = p0.ReadInt32();
			this.f0003a2 = p0.ReadInt32();
			this.f0003a3 = p0.ReadInt32();
			this.f0003a4 = p0.ReadInt32();
			this.f0003a5 = p0.ReadInt32();
			this.f0003a6 = p0.ReadUInt16();
			int num = (int)p0.BaseStream.Position;
			this.f0003a7 = p0.ReadInt32();
			this.f0003a8 = p0.ReadInt32();
			this.f0003a9 = p0.ReadInt32();
			this.f0003aa = p0.ReadInt32();
			this.f0003ab = p0.ReadInt32();
			this.f0003ac = p0.ReadInt32();
			this.f0003ad = p0.ReadInt32();
			this.f0003ae = p0.ReadInt32();
			this.f0003af = p0.ReadInt32();
			this.f0003b0 = p0.ReadInt32();
			this.f0003b1 = p0.ReadInt32();
			this.f0003b2 = p0.ReadInt32();
			this.f0003b3 = p0.ReadInt32();
			this.f0003b4 = p0.ReadInt32();
			this.f0003b5 = p0.ReadInt32();
			this.f0003b6 = p0.ReadInt32();
			this.f0003b7 = p0.ReadInt32();
			this.f0003b8 = p0.ReadInt32();
			this.f0003b9 = p0.ReadInt32();
			this.f0003ba = p0.ReadInt32();
			this.f0003bb = p0.ReadInt32();
			this.f0003bc = p0.ReadInt32();
			this.f0003bd = p0.ReadInt32();
			this.f0003be = p0.ReadInt32();
			this.f0003bf = p0.ReadInt32();
			this.f0003c0 = p0.ReadInt32();
			this.f0003c1 = p0.ReadInt32();
			this.f0003c2 = p0.ReadInt32();
			this.f0003c3 = p0.ReadInt32();
			this.f0003c4 = p0.ReadInt32();
			this.f0003c5 = p0.ReadInt32();
			this.f0003c6 = p0.ReadInt32();
			this.f0003c7 = p0.ReadInt32();
			this.f0003c8 = p0.ReadInt32();
			this.f0003c9 = p0.ReadInt32();
			this.f0003ca = p0.ReadInt32();
			this.f0003cb = p0.ReadInt32();
			this.f0003cc = p0.ReadInt32();
			this.f0003cd = p0.ReadInt32();
			this.f0003ce = p0.ReadInt32();
			this.f0003cf = p0.ReadInt32();
			this.f0003d0 = p0.ReadInt32();
			this.f0003d1 = p0.ReadInt32();
			this.f0003d2 = p0.ReadInt32();
			this.f0003d3 = p0.ReadInt32();
			this.f0003d4 = p0.ReadInt32();
			this.f0003d5 = p0.ReadInt32();
			this.f0003d6 = p0.ReadInt32();
			this.f0003d7 = p0.ReadInt32();
			this.f0003d8 = p0.ReadInt32();
			this.f0003d9 = p0.ReadInt32();
			this.f0003da = p0.ReadInt32();
			this.f0003db = p0.ReadInt32();
			this.f0003dc = p0.ReadInt32();
			this.f0003dd = p0.ReadInt32();
			this.f0003de = p0.ReadInt32();
			this.f0003df = p0.ReadInt32();
			this.f0003e0 = p0.ReadInt32();
			this.f0003e1 = p0.ReadInt32();
			this.f0003e2 = p0.ReadInt32();
			this.f0003e3 = p0.ReadInt32();
			this.f0003e4 = p0.ReadInt32();
			this.f0003e5 = p0.ReadInt32();
			this.f0003e6 = p0.ReadInt32();
			this.f0003e7 = p0.ReadInt32();
			this.f0003e8 = p0.ReadInt32();
			this.f0003e9 = p0.ReadInt32();
			this.f0003ea = p0.ReadInt32();
			this.f0003eb = p0.ReadInt32();
			this.f0003ec = p0.ReadInt32();
			this.f0003ed = p0.ReadInt32();
			this.f0003ee = p0.ReadInt32();
			this.f0003ef = p0.ReadInt32();
			this.f0003f0 = p0.ReadInt32();
			this.f0003f1 = p0.ReadInt32();
			this.f0003f2 = p0.ReadInt32();
			this.f0003f3 = p0.ReadInt32();
			this.f0003f4 = p0.ReadInt32();
			this.f0003f5 = p0.ReadInt32();
			this.f0003f6 = p0.ReadInt32();
			this.f0003f7 = p0.ReadInt32();
			this.f0003f8 = p0.ReadInt32();
			this.f0003f9 = p0.ReadInt32();
			this.f0003fa = p0.ReadInt32();
			this.f0003fb = p0.ReadInt32();
			this.f0003fc = p0.ReadInt32();
			this.f0003fd = p0.ReadInt32();
			this.f0003fe = p0.ReadInt32();
			this.f0003ff = p0.ReadInt32();
			this.f000400 = p0.ReadInt32();
			this.f000401 = p0.ReadInt32();
			this.f000402 = p0.ReadInt32();
			this.f000403 = p0.ReadInt32();
			this.f000404 = p0.ReadInt32();
			this.f000405 = p0.ReadInt32();
			this.f000406 = p0.ReadInt32();
			this.f000407 = p0.ReadInt32();
			this.f000408 = p0.ReadInt32();
			this.f000409 = p0.ReadInt32();
			this.f00040a = p0.ReadInt32();
			this.f00040b = p0.ReadInt32();
			this.f00040c = p0.ReadInt32();
			this.f00040d = p0.ReadInt32();
			this.f00040e = p0.ReadInt32();
			this.f00040f = p0.ReadInt32();
			this.f000410 = p0.ReadInt32();
			this.f000411 = p0.ReadInt32();
			this.f000412 = p0.ReadInt32();
			this.f000413 = p0.ReadInt32();
			this.f000414 = p0.ReadInt32();
			this.f000415 = p0.ReadInt32();
			this.f000416 = p0.ReadInt32();
			this.f000417 = p0.ReadInt32();
			this.f000418 = p0.ReadInt32();
			this.f000419 = p0.ReadInt32();
			this.f00041a = p0.ReadInt32();
			this.f00041b = p0.ReadInt32();
			this.f00041c = p0.ReadInt32();
			this.f00041d = p0.ReadInt32();
			this.f00041e = p0.ReadInt32();
			this.f00041f = p0.ReadInt32();
			this.f000420 = p0.ReadInt32();
			this.f000421 = p0.ReadInt32();
			this.f000422 = p0.ReadInt32();
			this.f000423 = p0.ReadInt32();
			this.f000424 = p0.ReadInt32();
			this.f000425 = p0.ReadInt32();
			this.f000426 = p0.ReadInt32();
			this.f000427 = p0.ReadInt32();
			this.f000428 = p0.ReadInt32();
			this.f000429 = p0.ReadInt32();
			this.f00042a = p0.ReadInt32();
			this.f00042b = p0.ReadInt32();
			this.f00042c = p0.ReadInt32();
			this.f00042d = p0.ReadInt32();
			this.f00042e = p0.ReadInt32();
			this.f00042f = p0.ReadInt32();
			this.f000430 = p0.ReadInt32();
			this.f000431 = p0.ReadInt32();
			this.f000432 = p0.ReadInt32();
			this.f000433 = p0.ReadInt32();
			this.f000434 = p0.ReadInt32();
			this.f000435 = p0.ReadInt32();
			this.f000436 = p0.ReadInt32();
			this.f000437 = p0.ReadInt32();
			this.f000438 = p0.ReadInt32();
			this.f000439 = p0.ReadInt32();
			this.f00043a = p0.ReadInt32();
			this.f00043b = p0.ReadInt32();
			this.f00043c = p0.ReadInt32();
			this.f00043d = p0.ReadInt32();
			this.f00043e = p0.ReadInt32();
			this.f00043f = p0.ReadInt32();
			this.f000440 = p0.ReadInt32();
			this.f000441 = p0.ReadInt32();
			this.f000442 = p0.ReadInt32();
			this.f000443 = p0.ReadInt32();
			this.f000444 = p0.ReadInt32();
			this.f000445 = p0.ReadInt32();
			this.f000446 = p0.ReadInt32();
			this.f000447 = p0.ReadInt32();
			this.f000448 = p0.ReadInt32();
			this.f000449 = p0.ReadInt32();
			this.f00044a = p0.ReadInt32();
			this.f00044b = p0.ReadInt32();
			this.f00044c = p0.ReadInt32();
			this.f00044d = p0.ReadInt32();
			this.f00044e = p0.ReadInt32();
			this.f00044f = p0.ReadInt32();
			this.f000450 = p0.ReadInt32();
			this.f000451 = p0.ReadInt32();
			this.f000452 = p0.ReadInt32();
			this.f000453 = p0.ReadInt32();
			this.f000454 = p0.ReadInt32();
			this.f000455 = p0.ReadInt32();
			this.f000456 = p0.ReadInt32();
			this.f000457 = p0.ReadInt32();
			this.f000458 = p0.ReadInt32();
			this.f000459 = p0.ReadInt32();
			this.f00045a = p0.ReadInt32();
			this.f00045b = p0.ReadInt32();
			this.f00045c = p0.ReadInt32();
			this.f00045d = p0.ReadInt32();
			this.f00045e = p0.ReadInt32();
			this.f00045f = p0.ReadInt32();
			this.f000460 = p0.ReadInt32();
			if (this.f0003a6 >= 108)
			{
				this.f000461 = p0.ReadInt32();
				this.f000462 = p0.ReadInt32();
				this.f000463 = p0.ReadInt32();
				this.f000464 = p0.ReadInt32();
				this.f000465 = p0.ReadInt32();
				this.f000466 = p0.ReadInt32();
				this.f000467 = p0.ReadInt32();
				this.f000468 = p0.ReadInt32();
				this.f000469 = p0.ReadInt32();
				this.f00046a = p0.ReadInt32();
				this.f00046b = p0.ReadInt32();
				this.f00046c = p0.ReadInt32();
				this.f00046d = p0.ReadInt32();
				this.f00046e = p0.ReadInt32();
				this.f00046f = p0.ReadInt32();
				this.f000470 = p0.ReadInt32();
				this.f000471 = p0.ReadInt32();
				this.f000472 = p0.ReadInt32();
				this.f000473 = p0.ReadInt32();
				this.f000474 = p0.ReadInt32();
				this.f000475 = p0.ReadInt32();
				this.f000476 = p0.ReadInt32();
				this.f000477 = p0.ReadInt32();
				this.f000478 = p0.ReadInt32();
				this.f000479 = p0.ReadInt32();
				this.f00047a = p0.ReadInt32();
				this.f00047b = p0.ReadInt32();
				this.f00047c = p0.ReadInt32();
				this.f00047d = p0.ReadInt32();
				this.f00047e = p0.ReadInt32();
			}
			if (this.f0003a6 >= 136)
			{
				this.f00047f = p0.ReadInt32();
				this.f000480 = p0.ReadInt32();
				this.f000481 = p0.ReadInt32();
				this.f000482 = p0.ReadInt32();
				this.f000483 = p0.ReadInt32();
				this.f000484 = p0.ReadInt32();
				this.f000485 = p0.ReadInt32();
				this.f000486 = p0.ReadInt32();
				this.f000487 = p0.ReadInt32();
				this.f000488 = p0.ReadInt32();
				this.f000489 = p0.ReadInt32();
				this.f00048a = p0.ReadInt32();
				this.f00048b = p0.ReadInt32();
				this.f00048c = p0.ReadInt32();
				this.f00048d = p0.ReadInt32();
				this.f00048e = p0.ReadInt32();
				this.f00048f = p0.ReadInt32();
				this.f000490 = p0.ReadInt32();
				this.f000491 = p0.ReadInt32();
				this.f000492 = p0.ReadInt32();
				this.f000493 = p0.ReadInt32();
				this.f000494 = p0.ReadInt32();
				this.f000495 = p0.ReadInt32();
				this.f000496 = p0.ReadInt32();
				this.f000497 = p0.ReadInt32();
				this.f000498 = p0.ReadInt32();
				this.f000499 = p0.ReadInt32();
				this.f00049a = p0.ReadInt32();
				this.f00049b = p0.ReadInt32();
				this.f00049c = p0.ReadInt32();
				this.f00049d = p0.ReadInt32();
				this.f00049e = p0.ReadInt32();
				this.f00049f = p0.ReadInt32();
				this.f0004a0 = p0.ReadInt32();
				this.f0004a1 = p0.ReadInt32();
				this.f0004a2 = p0.ReadInt32();
				this.f0004a3 = p0.ReadInt32();
				this.f0004a4 = p0.ReadInt32();
				this.f0004a5 = p0.ReadInt32();
				this.f0004a6 = p0.ReadInt32();
				this.f0004a7 = p0.ReadInt32();
				this.f0004a8 = p0.ReadInt32();
				this.f0004a9 = p0.ReadInt32();
				this.f0004aa = p0.ReadInt32();
				this.f0004ab = p0.ReadInt32();
				this.f0004ac = p0.ReadInt32();
				this.f0004ad = p0.ReadInt32();
				this.f0004ae = p0.ReadInt32();
				this.f0004af = p0.ReadInt32();
				this.f0004b0 = p0.ReadInt32();
				this.f0004b1 = p0.ReadInt32();
				this.f0004b2 = p0.ReadInt32();
				this.f0004b3 = p0.ReadInt32();
				this.f0004b4 = p0.ReadInt32();
				this.f0004b5 = p0.ReadInt32();
				this.f0004b6 = p0.ReadInt32();
			}
			ushort num2 = this.f0003a6;
			ushort num3 = this.f0003a6;
			if (this.f0003a6 >= 108)
			{
				p0.BaseStream.Position = (long)(num + (int)(this.f0003a6 * 8));
				int num4 = (int)p0.ReadUInt16();
				if (num4 >= 2)
				{
					this.f00036e = (enum0000b3)p0.ReadUInt16();
					this.f000376 = (int)p0.ReadUInt16();
				}
			}
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x0001B384 File Offset: 0x00019584
		internal void m000006(Stream p0)
		{
			BinaryWriter binaryWriter = new BinaryWriter(p0, Encoding.Unicode);
			binaryWriter.Write(this.f00036d);
			binaryWriter.Write(193);
			binaryWriter.Write(this.f00036f);
			binaryWriter.Write(this.f000370);
			binaryWriter.Write(this.f000371);
			ushort num = 0;
			if (this.f000372)
			{
				num |= 1;
			}
			if (this.f000373)
			{
				num |= 2;
			}
			if (this.f000374)
			{
				num |= 4;
			}
			if (this.f000375)
			{
				num |= 8;
			}
			num |= Convert.ToUInt16(240 & this.f000376 << 4);
			if (this.f000377)
			{
				num |= 256;
			}
			if (this.f000378)
			{
				num |= 512;
			}
			if (this.f000379)
			{
				num |= 1024;
			}
			if (this.f00037a)
			{
				num |= 2048;
			}
			if (this.f00037b)
			{
				num |= 4096;
			}
			binaryWriter.Write(num);
			binaryWriter.Write(this.f00037d);
			binaryWriter.Write(this.f00037e);
			binaryWriter.Write(this.f00037f);
			byte b = 0;
			if (this.f000380)
			{
				b |= 1;
			}
			if (this.f000381)
			{
				b |= 2;
			}
			if (this.f000382)
			{
				b |= 4;
			}
			if (this.f000383)
			{
				b |= 8;
			}
			if (this.f000384)
			{
				b |= 16;
			}
			binaryWriter.Write(b);
			binaryWriter.Write(this.f000385);
			binaryWriter.Write(this.f000386);
			binaryWriter.Write(this.f000387);
			binaryWriter.Write(this.f000388);
			binaryWriter.Write(this.f000389);
			binaryWriter.Write(this.f00038a);
			binaryWriter.Write(this.f00038b);
			binaryWriter.Write(this.f00038c);
			binaryWriter.Write(this.f00038d);
			binaryWriter.Seek(18, SeekOrigin.Current);
			binaryWriter.Write(this.f00038e);
			binaryWriter.Write(this.f00038f);
			binaryWriter.Write(this.f000390);
			binaryWriter.Write(this.f000391);
			binaryWriter.Write(this.f000392);
			binaryWriter.Write(this.f000393);
			binaryWriter.Write(this.f000394);
			binaryWriter.Write(this.f000395);
			binaryWriter.Write(this.f000396);
			binaryWriter.Write(this.f000397);
			binaryWriter.Write(this.f000398);
			binaryWriter.Write(this.f000399);
			binaryWriter.Write(this.f00039a);
			binaryWriter.Write(this.f00039b);
			binaryWriter.Write(this.f00039c);
			binaryWriter.Write(this.f00039d);
			binaryWriter.Write(this.f00039e);
			binaryWriter.Write(this.f00039f);
			binaryWriter.Write(this.f0003a0);
			binaryWriter.Write(this.f0003a1);
			binaryWriter.Write(this.f0003a2);
			binaryWriter.Write(this.f0003a3);
			binaryWriter.Write(this.f0003a4);
			binaryWriter.Write(this.f0003a5);
			binaryWriter.Write(this.f0003a6);
			binaryWriter.Write(this.f0003a7);
			binaryWriter.Write(this.f0003a8);
			binaryWriter.Write(this.f0003a9);
			binaryWriter.Write(this.f0003aa);
			binaryWriter.Write(this.f0003ab);
			binaryWriter.Write(this.f0003ac);
			binaryWriter.Write(this.f0003ad);
			binaryWriter.Write(this.f0003ae);
			binaryWriter.Write(this.f0003af);
			binaryWriter.Write(this.f0003b0);
			binaryWriter.Write(this.f0003b1);
			binaryWriter.Write(this.f0003b2);
			binaryWriter.Write(this.f0003b3);
			binaryWriter.Write(this.f0003b4);
			binaryWriter.Write(this.f0003b5);
			binaryWriter.Write(this.f0003b6);
			binaryWriter.Write(this.f0003b7);
			binaryWriter.Write(this.f0003b8);
			binaryWriter.Write(this.f0003b9);
			binaryWriter.Write(this.f0003ba);
			binaryWriter.Write(this.f0003bb);
			binaryWriter.Write(this.f0003bc);
			binaryWriter.Write(this.f0003bd);
			binaryWriter.Write(this.f0003be);
			binaryWriter.Write(this.f0003bf);
			binaryWriter.Write(this.f0003c0);
			binaryWriter.Write(this.f0003c1);
			binaryWriter.Write(this.f0003c2);
			binaryWriter.Write(this.f0003c3);
			binaryWriter.Write(this.f0003c4);
			binaryWriter.Write(this.f0003c5);
			binaryWriter.Write(this.f0003c6);
			binaryWriter.Write(this.f0003c7);
			binaryWriter.Write(this.f0003c8);
			binaryWriter.Write(this.f0003c9);
			binaryWriter.Write(this.f0003ca);
			binaryWriter.Write(this.f0003cb);
			binaryWriter.Write(this.f0003cc);
			binaryWriter.Write(this.f0003cd);
			binaryWriter.Write(this.f0003ce);
			binaryWriter.Write(this.f0003cf);
			binaryWriter.Write(this.f0003d0);
			binaryWriter.Write(this.f0003d1);
			binaryWriter.Write(this.f0003d2);
			binaryWriter.Write(this.f0003d3);
			binaryWriter.Write(this.f0003d4);
			binaryWriter.Write(this.f0003d5);
			binaryWriter.Write(this.f0003d6);
			binaryWriter.Write(this.f0003d7);
			binaryWriter.Write(this.f0003d8);
			binaryWriter.Write(this.f0003d9);
			binaryWriter.Write(this.f0003da);
			binaryWriter.Write(this.f0003db);
			binaryWriter.Write(this.f0003dc);
			binaryWriter.Write(this.f0003dd);
			binaryWriter.Write(this.f0003de);
			binaryWriter.Write(this.f0003df);
			binaryWriter.Write(this.f0003e0);
			binaryWriter.Write(this.f0003e1);
			binaryWriter.Write(this.f0003e2);
			binaryWriter.Write(this.f0003e3);
			binaryWriter.Write(this.f0003e4);
			binaryWriter.Write(this.f0003e5);
			binaryWriter.Write(this.f0003e6);
			binaryWriter.Write(this.f0003e7);
			binaryWriter.Write(this.f0003e8);
			binaryWriter.Write(this.f0003e9);
			binaryWriter.Write(this.f0003ea);
			binaryWriter.Write(this.f0003eb);
			binaryWriter.Write(this.f0003ec);
			binaryWriter.Write(this.f0003ed);
			binaryWriter.Write(this.f0003ee);
			binaryWriter.Write(this.f0003ef);
			binaryWriter.Write(this.f0003f0);
			binaryWriter.Write(this.f0003f1);
			binaryWriter.Write(this.f0003f2);
			binaryWriter.Write(this.f0003f3);
			binaryWriter.Write(this.f0003f4);
			binaryWriter.Write(this.f0003f5);
			binaryWriter.Write(this.f0003f6);
			binaryWriter.Write(this.f0003f7);
			binaryWriter.Write(this.f0003f8);
			binaryWriter.Write(this.f0003f9);
			binaryWriter.Write(this.f0003fa);
			binaryWriter.Write(this.f0003fb);
			binaryWriter.Write(this.f0003fc);
			binaryWriter.Write(this.f0003fd);
			binaryWriter.Write(this.f0003fe);
			binaryWriter.Write(this.f0003ff);
			binaryWriter.Write(this.f000400);
			binaryWriter.Write(this.f000401);
			binaryWriter.Write(this.f000402);
			binaryWriter.Write(this.f000403);
			binaryWriter.Write(this.f000404);
			binaryWriter.Write(this.f000405);
			binaryWriter.Write(this.f000406);
			binaryWriter.Write(this.f000407);
			binaryWriter.Write(this.f000408);
			binaryWriter.Write(this.f000409);
			binaryWriter.Write(this.f00040a);
			binaryWriter.Write(this.f00040b);
			binaryWriter.Write(this.f00040c);
			binaryWriter.Write(this.f00040d);
			binaryWriter.Write(this.f00040e);
			binaryWriter.Write(this.f00040f);
			binaryWriter.Write(this.f000410);
			binaryWriter.Write(this.f000411);
			binaryWriter.Write(this.f000412);
			binaryWriter.Write(this.f000413);
			binaryWriter.Write(this.f000414);
			binaryWriter.Write(this.f000415);
			binaryWriter.Write(this.f000416);
			binaryWriter.Write(this.f000417);
			binaryWriter.Write(this.f000418);
			binaryWriter.Write(this.f000419);
			binaryWriter.Write(this.f00041a);
			binaryWriter.Write(this.f00041b);
			binaryWriter.Write(this.f00041c);
			binaryWriter.Write(this.f00041d);
			binaryWriter.Write(this.f00041e);
			binaryWriter.Write(this.f00041f);
			binaryWriter.Write(this.f000420);
			binaryWriter.Write(this.f000421);
			binaryWriter.Write(this.f000422);
			binaryWriter.Write(this.f000423);
			binaryWriter.Write(this.f000424);
			binaryWriter.Write(this.f000425);
			binaryWriter.Write(this.f000426);
			binaryWriter.Write(this.f000427);
			binaryWriter.Write(this.f000428);
			binaryWriter.Write(this.f000429);
			binaryWriter.Write(this.f00042a);
			binaryWriter.Write(this.f00042b);
			binaryWriter.Write(this.f00042c);
			binaryWriter.Write(this.f00042d);
			binaryWriter.Write(this.f00042e);
			binaryWriter.Write(this.f00042f);
			binaryWriter.Write(this.f000430);
			binaryWriter.Write(this.f000431);
			binaryWriter.Write(this.f000432);
			binaryWriter.Write(this.f000433);
			binaryWriter.Write(this.f000434);
			binaryWriter.Write(this.f000435);
			binaryWriter.Write(this.f000436);
			binaryWriter.Write(this.f000437);
			binaryWriter.Write(this.f000438);
			binaryWriter.Write(this.f000439);
			binaryWriter.Write(this.f00043a);
			binaryWriter.Write(this.f00043b);
			binaryWriter.Write(this.f00043c);
			binaryWriter.Write(this.f00043d);
			binaryWriter.Write(this.f00043e);
			binaryWriter.Write(this.f00043f);
			binaryWriter.Write(this.f000440);
			binaryWriter.Write(this.f000441);
			binaryWriter.Write(this.f000442);
			binaryWriter.Write(this.f000443);
			binaryWriter.Write(this.f000444);
			binaryWriter.Write(this.f000445);
			binaryWriter.Write(this.f000446);
			binaryWriter.Write(this.f000447);
			binaryWriter.Write(this.f000448);
			binaryWriter.Write(this.f000449);
			binaryWriter.Write(this.f00044a);
			binaryWriter.Write(this.f00044b);
			binaryWriter.Write(this.f00044c);
			binaryWriter.Write(this.f00044d);
			binaryWriter.Write(this.f00044e);
			binaryWriter.Write(this.f00044f);
			binaryWriter.Write(this.f000450);
			binaryWriter.Write(this.f000451);
			binaryWriter.Write(this.f000452);
			binaryWriter.Write(this.f000453);
			binaryWriter.Write(this.f000454);
			binaryWriter.Write(this.f000455);
			binaryWriter.Write(this.f000456);
			binaryWriter.Write(this.f000457);
			binaryWriter.Write(this.f000458);
			binaryWriter.Write(this.f000459);
			binaryWriter.Write(this.f00045a);
			binaryWriter.Write(this.f00045b);
			binaryWriter.Write(this.f00045c);
			binaryWriter.Write(this.f00045d);
			binaryWriter.Write(this.f00045e);
			binaryWriter.Write(this.f00045f);
			binaryWriter.Write(this.f000460);
			binaryWriter.Write(this.f000461);
			binaryWriter.Write(this.f000462);
			binaryWriter.Write(this.f000463);
			binaryWriter.Write(this.f000464);
			binaryWriter.Write(this.f000465);
			binaryWriter.Write(this.f000466);
			binaryWriter.Write(this.f000467);
			binaryWriter.Write(this.f000468);
			binaryWriter.Write(this.f000469);
			binaryWriter.Write(this.f00046a);
			binaryWriter.Write(this.f00046b);
			binaryWriter.Write(this.f00046c);
			binaryWriter.Write(this.f00046d);
			binaryWriter.Write(this.f00046e);
			binaryWriter.Write(this.f00046f);
			binaryWriter.Write(this.f000470);
			binaryWriter.Write(this.f000471);
			binaryWriter.Write(this.f000472);
			binaryWriter.Write(this.f000473);
			binaryWriter.Write(this.f000474);
			binaryWriter.Write(this.f000475);
			binaryWriter.Write(this.f000476);
			binaryWriter.Write(this.f000477);
			binaryWriter.Write(this.f000478);
			binaryWriter.Write(this.f000479);
			binaryWriter.Write(this.f00047a);
			binaryWriter.Write(this.f00047b);
			binaryWriter.Write(this.f00047c);
			binaryWriter.Write(this.f00047d);
			binaryWriter.Write(this.f00047e);
			binaryWriter.Write(this.f00047f);
			binaryWriter.Write(this.f000480);
			binaryWriter.Write(this.f000481);
			binaryWriter.Write(this.f000482);
			binaryWriter.Write(this.f000483);
			binaryWriter.Write(this.f000484);
			binaryWriter.Write(this.f000485);
			binaryWriter.Write(this.f000486);
			binaryWriter.Write(this.f000487);
			binaryWriter.Write(this.f000488);
			binaryWriter.Write(this.f000489);
			binaryWriter.Write(this.f00048a);
			binaryWriter.Write(this.f00048b);
			binaryWriter.Write(this.f00048c);
			binaryWriter.Write(this.f00048d);
			binaryWriter.Write(this.f00048e);
			binaryWriter.Write(this.f00048f);
			binaryWriter.Write(this.f000490);
			binaryWriter.Write(this.f000491);
			binaryWriter.Write(this.f000492);
			binaryWriter.Write(this.f000493);
			binaryWriter.Write(this.f000494);
			binaryWriter.Write(this.f000495);
			binaryWriter.Write(this.f000496);
			binaryWriter.Write(this.f000497);
			binaryWriter.Write(this.f000498);
			binaryWriter.Write(this.f000499);
			binaryWriter.Write(this.f00049a);
			binaryWriter.Write(this.f00049b);
			binaryWriter.Write(this.f00049c);
			binaryWriter.Write(this.f00049d);
			binaryWriter.Write(this.f00049e);
			binaryWriter.Write(this.f00049f);
			binaryWriter.Write(this.f0004a0);
			binaryWriter.Write(this.f0004a1);
			binaryWriter.Write(this.f0004a2);
			binaryWriter.Write(this.f0004a3);
			binaryWriter.Write(this.f0004a4);
			binaryWriter.Write(this.f0004a5);
			binaryWriter.Write(this.f0004a6);
			binaryWriter.Write(this.f0004a7);
			binaryWriter.Write(this.f0004a8);
			binaryWriter.Write(this.f0004a9);
			binaryWriter.Write(this.f0004aa);
			binaryWriter.Write(this.f0004ab);
			binaryWriter.Write(this.f0004ac);
			binaryWriter.Write(this.f0004ad);
			binaryWriter.Write(this.f0004ae);
			binaryWriter.Write(this.f0004af);
			binaryWriter.Write(this.f0004b0);
			binaryWriter.Write(this.f0004b1);
			binaryWriter.Write(this.f0004b2);
			binaryWriter.Write(this.f0004b3);
			binaryWriter.Write(this.f0004b4);
			binaryWriter.Write(this.f0004b5);
			binaryWriter.Write(this.f0004b6);
			int num2 = (int)(this.f0003a6 - 136);
			for (int i = 0; i < num2; i++)
			{
				binaryWriter.Write(this.f0003e9);
				binaryWriter.Write(0);
			}
			binaryWriter.Write(2);
			binaryWriter.Write((ushort)this.f00036e);
			binaryWriter.Write(0);
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x0001C3A0 File Offset: 0x0001A5A0
		internal new string ToString()
		{
			return c0001c3.m00064d(this, "FIB");
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x0001C3B0 File Offset: 0x0001A5B0
		internal int m0001ac(int p0)
		{
			if (p0 < this.f000393)
			{
				return p0;
			}
			int num = p0 - this.f000393;
			if (num < this.f000394)
			{
				return num;
			}
			num -= this.f000394;
			if (num < this.f000395)
			{
				return num;
			}
			num -= this.f000395;
			if (num < this.f000396)
			{
				return num;
			}
			num -= this.f000396;
			if (num < this.f000397)
			{
				return num;
			}
			num -= this.f000397;
			if (num < this.f000398)
			{
				return num;
			}
			num -= this.f000398;
			if (num < this.f000399)
			{
				return num;
			}
			num -= this.f000399;
			if (num < this.f00039a)
			{
				return num;
			}
			throw new InvalidOperationException(string.Format(string.Intern("Attempted to aim {0} characters past the end of the text. "), num));
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x0001C474 File Offset: 0x0001A674
		internal int m0001ad(enum0000b5 p0, int p1)
		{
			if (p0 == enum0000b5.f000044)
			{
				return p1;
			}
			int num = p1 + this.f000393;
			if (p0 == enum0000b5.f0004d5)
			{
				return num;
			}
			num += this.f000394;
			if (p0 == enum0000b5.f000045)
			{
				return num;
			}
			num += this.f000395;
			num += this.f000396;
			if (p0 == enum0000b5.f00008f)
			{
				return num;
			}
			num += this.f000397;
			if (p0 == enum0000b5.f0004d6)
			{
				return num;
			}
			num += this.f000398;
			if (p0 == enum0000b5.f0004d7)
			{
				return num;
			}
			num += this.f000399;
			if (p0 == enum0000b5.f0004d8)
			{
				return num;
			}
			throw new InvalidOperationException(string.Intern("Unknown subdocument type specified."));
		}

		// Token: 0x04000497 RID: 1175
		internal const int f000366 = 68;

		// Token: 0x04000498 RID: 1176
		internal const int f000367 = 93;

		// Token: 0x04000499 RID: 1177
		internal const int f000368 = 108;

		// Token: 0x0400049A RID: 1178
		internal const int f000369 = 136;

		// Token: 0x0400049B RID: 1179
		internal const int f00036a = 164;

		// Token: 0x0400049C RID: 1180
		internal const int f00036b = 183;

		// Token: 0x0400049D RID: 1181
		private const int f00036c = 898;

		// Token: 0x0400049E RID: 1182
		public ushort f00036d;

		// Token: 0x0400049F RID: 1183
		public enum0000b3 f00036e;

		// Token: 0x040004A0 RID: 1184
		public ushort f00036f;

		// Token: 0x040004A1 RID: 1185
		public short f000370;

		// Token: 0x040004A2 RID: 1186
		public short f000371;

		// Token: 0x040004A3 RID: 1187
		public bool f000372;

		// Token: 0x040004A4 RID: 1188
		public bool f000373;

		// Token: 0x040004A5 RID: 1189
		public bool f000374;

		// Token: 0x040004A6 RID: 1190
		public bool f000375;

		// Token: 0x040004A7 RID: 1191
		public int f000376;

		// Token: 0x040004A8 RID: 1192
		public bool f000377;

		// Token: 0x040004A9 RID: 1193
		public bool f000378;

		// Token: 0x040004AA RID: 1194
		public bool f000379;

		// Token: 0x040004AB RID: 1195
		public bool f00037a;

		// Token: 0x040004AC RID: 1196
		public bool f00037b;

		// Token: 0x040004AD RID: 1197
		public bool f00037c;

		// Token: 0x040004AE RID: 1198
		public ushort f00037d;

		// Token: 0x040004AF RID: 1199
		public int f00037e;

		// Token: 0x040004B0 RID: 1200
		public byte f00037f;

		// Token: 0x040004B1 RID: 1201
		public bool f000380;

		// Token: 0x040004B2 RID: 1202
		public bool f000381;

		// Token: 0x040004B3 RID: 1203
		public bool f000382;

		// Token: 0x040004B4 RID: 1204
		public bool f000383;

		// Token: 0x040004B5 RID: 1205
		public bool f000384;

		// Token: 0x040004B6 RID: 1206
		public ushort f000385;

		// Token: 0x040004B7 RID: 1207
		public ushort f000386;

		// Token: 0x040004B8 RID: 1208
		public int f000387;

		// Token: 0x040004B9 RID: 1209
		public int f000388;

		// Token: 0x040004BA RID: 1210
		public ushort f000389;

		// Token: 0x040004BB RID: 1211
		public ushort f00038a;

		// Token: 0x040004BC RID: 1212
		public ushort f00038b;

		// Token: 0x040004BD RID: 1213
		public ushort f00038c;

		// Token: 0x040004BE RID: 1214
		public ushort f00038d;

		// Token: 0x040004BF RID: 1215
		public short f00038e;

		// Token: 0x040004C0 RID: 1216
		public ushort f00038f;

		// Token: 0x040004C1 RID: 1217
		public int f000390;

		// Token: 0x040004C2 RID: 1218
		public int f000391;

		// Token: 0x040004C3 RID: 1219
		public int f000392;

		// Token: 0x040004C4 RID: 1220
		public int f000393;

		// Token: 0x040004C5 RID: 1221
		public int f000394;

		// Token: 0x040004C6 RID: 1222
		public int f000395;

		// Token: 0x040004C7 RID: 1223
		public int f000396;

		// Token: 0x040004C8 RID: 1224
		public int f000397;

		// Token: 0x040004C9 RID: 1225
		public int f000398;

		// Token: 0x040004CA RID: 1226
		public int f000399;

		// Token: 0x040004CB RID: 1227
		public int f00039a;

		// Token: 0x040004CC RID: 1228
		public int f00039b;

		// Token: 0x040004CD RID: 1229
		public int f00039c;

		// Token: 0x040004CE RID: 1230
		public int f00039d;

		// Token: 0x040004CF RID: 1231
		public int f00039e;

		// Token: 0x040004D0 RID: 1232
		public int f00039f;

		// Token: 0x040004D1 RID: 1233
		public int f0003a0;

		// Token: 0x040004D2 RID: 1234
		public int f0003a1;

		// Token: 0x040004D3 RID: 1235
		public int f0003a2;

		// Token: 0x040004D4 RID: 1236
		public int f0003a3;

		// Token: 0x040004D5 RID: 1237
		public int f0003a4;

		// Token: 0x040004D6 RID: 1238
		public int f0003a5;

		// Token: 0x040004D7 RID: 1239
		public ushort f0003a6;

		// Token: 0x040004D8 RID: 1240
		public int f0003a7;

		// Token: 0x040004D9 RID: 1241
		public int f0003a8;

		// Token: 0x040004DA RID: 1242
		public int f0003a9;

		// Token: 0x040004DB RID: 1243
		public int f0003aa;

		// Token: 0x040004DC RID: 1244
		public int f0003ab;

		// Token: 0x040004DD RID: 1245
		public int f0003ac;

		// Token: 0x040004DE RID: 1246
		public int f0003ad;

		// Token: 0x040004DF RID: 1247
		public int f0003ae;

		// Token: 0x040004E0 RID: 1248
		public int f0003af;

		// Token: 0x040004E1 RID: 1249
		public int f0003b0;

		// Token: 0x040004E2 RID: 1250
		public int f0003b1;

		// Token: 0x040004E3 RID: 1251
		public int f0003b2;

		// Token: 0x040004E4 RID: 1252
		public int f0003b3;

		// Token: 0x040004E5 RID: 1253
		public int f0003b4;

		// Token: 0x040004E6 RID: 1254
		public int f0003b5;

		// Token: 0x040004E7 RID: 1255
		public int f0003b6;

		// Token: 0x040004E8 RID: 1256
		public int f0003b7;

		// Token: 0x040004E9 RID: 1257
		public int f0003b8;

		// Token: 0x040004EA RID: 1258
		public int f0003b9;

		// Token: 0x040004EB RID: 1259
		public int f0003ba;

		// Token: 0x040004EC RID: 1260
		public int f0003bb;

		// Token: 0x040004ED RID: 1261
		public int f0003bc;

		// Token: 0x040004EE RID: 1262
		public int f0003bd;

		// Token: 0x040004EF RID: 1263
		public int f0003be;

		// Token: 0x040004F0 RID: 1264
		public int f0003bf;

		// Token: 0x040004F1 RID: 1265
		public int f0003c0;

		// Token: 0x040004F2 RID: 1266
		public int f0003c1;

		// Token: 0x040004F3 RID: 1267
		public int f0003c2;

		// Token: 0x040004F4 RID: 1268
		public int f0003c3;

		// Token: 0x040004F5 RID: 1269
		public int f0003c4;

		// Token: 0x040004F6 RID: 1270
		public int f0003c5;

		// Token: 0x040004F7 RID: 1271
		public int f0003c6;

		// Token: 0x040004F8 RID: 1272
		public int f0003c7;

		// Token: 0x040004F9 RID: 1273
		public int f0003c8;

		// Token: 0x040004FA RID: 1274
		public int f0003c9;

		// Token: 0x040004FB RID: 1275
		public int f0003ca;

		// Token: 0x040004FC RID: 1276
		public int f0003cb;

		// Token: 0x040004FD RID: 1277
		public int f0003cc;

		// Token: 0x040004FE RID: 1278
		public int f0003cd;

		// Token: 0x040004FF RID: 1279
		public int f0003ce;

		// Token: 0x04000500 RID: 1280
		public int f0003cf;

		// Token: 0x04000501 RID: 1281
		public int f0003d0;

		// Token: 0x04000502 RID: 1282
		public int f0003d1;

		// Token: 0x04000503 RID: 1283
		public int f0003d2;

		// Token: 0x04000504 RID: 1284
		public int f0003d3;

		// Token: 0x04000505 RID: 1285
		public int f0003d4;

		// Token: 0x04000506 RID: 1286
		public int f0003d5;

		// Token: 0x04000507 RID: 1287
		public int f0003d6;

		// Token: 0x04000508 RID: 1288
		public int f0003d7;

		// Token: 0x04000509 RID: 1289
		public int f0003d8;

		// Token: 0x0400050A RID: 1290
		public int f0003d9;

		// Token: 0x0400050B RID: 1291
		public int f0003da;

		// Token: 0x0400050C RID: 1292
		public int f0003db;

		// Token: 0x0400050D RID: 1293
		public int f0003dc;

		// Token: 0x0400050E RID: 1294
		public int f0003dd;

		// Token: 0x0400050F RID: 1295
		public int f0003de;

		// Token: 0x04000510 RID: 1296
		public int f0003df;

		// Token: 0x04000511 RID: 1297
		public int f0003e0;

		// Token: 0x04000512 RID: 1298
		public int f0003e1;

		// Token: 0x04000513 RID: 1299
		public int f0003e2;

		// Token: 0x04000514 RID: 1300
		public int f0003e3;

		// Token: 0x04000515 RID: 1301
		public int f0003e4;

		// Token: 0x04000516 RID: 1302
		public int f0003e5;

		// Token: 0x04000517 RID: 1303
		public int f0003e6;

		// Token: 0x04000518 RID: 1304
		public int f0003e7;

		// Token: 0x04000519 RID: 1305
		public int f0003e8;

		// Token: 0x0400051A RID: 1306
		public int f0003e9;

		// Token: 0x0400051B RID: 1307
		public int f0003ea;

		// Token: 0x0400051C RID: 1308
		public int f0003eb;

		// Token: 0x0400051D RID: 1309
		public int f0003ec;

		// Token: 0x0400051E RID: 1310
		public int f0003ed;

		// Token: 0x0400051F RID: 1311
		public int f0003ee;

		// Token: 0x04000520 RID: 1312
		public int f0003ef;

		// Token: 0x04000521 RID: 1313
		public int f0003f0;

		// Token: 0x04000522 RID: 1314
		public int f0003f1;

		// Token: 0x04000523 RID: 1315
		public int f0003f2;

		// Token: 0x04000524 RID: 1316
		public int f0003f3;

		// Token: 0x04000525 RID: 1317
		public int f0003f4;

		// Token: 0x04000526 RID: 1318
		public int f0003f5;

		// Token: 0x04000527 RID: 1319
		public int f0003f6;

		// Token: 0x04000528 RID: 1320
		public int f0003f7;

		// Token: 0x04000529 RID: 1321
		public int f0003f8;

		// Token: 0x0400052A RID: 1322
		public int f0003f9;

		// Token: 0x0400052B RID: 1323
		public int f0003fa;

		// Token: 0x0400052C RID: 1324
		public int f0003fb;

		// Token: 0x0400052D RID: 1325
		public int f0003fc;

		// Token: 0x0400052E RID: 1326
		public int f0003fd;

		// Token: 0x0400052F RID: 1327
		public int f0003fe;

		// Token: 0x04000530 RID: 1328
		public int f0003ff;

		// Token: 0x04000531 RID: 1329
		public int f000400;

		// Token: 0x04000532 RID: 1330
		public int f000401;

		// Token: 0x04000533 RID: 1331
		public int f000402;

		// Token: 0x04000534 RID: 1332
		public int f000403;

		// Token: 0x04000535 RID: 1333
		public int f000404;

		// Token: 0x04000536 RID: 1334
		public int f000405;

		// Token: 0x04000537 RID: 1335
		public int f000406;

		// Token: 0x04000538 RID: 1336
		public int f000407;

		// Token: 0x04000539 RID: 1337
		public int f000408;

		// Token: 0x0400053A RID: 1338
		public int f000409;

		// Token: 0x0400053B RID: 1339
		public int f00040a;

		// Token: 0x0400053C RID: 1340
		public int f00040b;

		// Token: 0x0400053D RID: 1341
		public int f00040c;

		// Token: 0x0400053E RID: 1342
		public int f00040d;

		// Token: 0x0400053F RID: 1343
		public int f00040e;

		// Token: 0x04000540 RID: 1344
		public int f00040f;

		// Token: 0x04000541 RID: 1345
		public int f000410;

		// Token: 0x04000542 RID: 1346
		public int f000411;

		// Token: 0x04000543 RID: 1347
		public int f000412;

		// Token: 0x04000544 RID: 1348
		public int f000413;

		// Token: 0x04000545 RID: 1349
		public int f000414;

		// Token: 0x04000546 RID: 1350
		public int f000415;

		// Token: 0x04000547 RID: 1351
		public int f000416;

		// Token: 0x04000548 RID: 1352
		public int f000417;

		// Token: 0x04000549 RID: 1353
		public int f000418;

		// Token: 0x0400054A RID: 1354
		public int f000419;

		// Token: 0x0400054B RID: 1355
		public int f00041a;

		// Token: 0x0400054C RID: 1356
		public int f00041b;

		// Token: 0x0400054D RID: 1357
		public int f00041c;

		// Token: 0x0400054E RID: 1358
		public int f00041d;

		// Token: 0x0400054F RID: 1359
		public int f00041e;

		// Token: 0x04000550 RID: 1360
		public int f00041f;

		// Token: 0x04000551 RID: 1361
		public int f000420;

		// Token: 0x04000552 RID: 1362
		public int f000421;

		// Token: 0x04000553 RID: 1363
		public int f000422;

		// Token: 0x04000554 RID: 1364
		public int f000423;

		// Token: 0x04000555 RID: 1365
		public int f000424;

		// Token: 0x04000556 RID: 1366
		public int f000425;

		// Token: 0x04000557 RID: 1367
		public int f000426;

		// Token: 0x04000558 RID: 1368
		public int f000427;

		// Token: 0x04000559 RID: 1369
		public int f000428;

		// Token: 0x0400055A RID: 1370
		public int f000429;

		// Token: 0x0400055B RID: 1371
		public int f00042a;

		// Token: 0x0400055C RID: 1372
		public int f00042b;

		// Token: 0x0400055D RID: 1373
		public int f00042c;

		// Token: 0x0400055E RID: 1374
		public int f00042d;

		// Token: 0x0400055F RID: 1375
		public int f00042e;

		// Token: 0x04000560 RID: 1376
		public int f00042f;

		// Token: 0x04000561 RID: 1377
		public int f000430;

		// Token: 0x04000562 RID: 1378
		public int f000431;

		// Token: 0x04000563 RID: 1379
		public int f000432;

		// Token: 0x04000564 RID: 1380
		public int f000433;

		// Token: 0x04000565 RID: 1381
		public int f000434;

		// Token: 0x04000566 RID: 1382
		public int f000435;

		// Token: 0x04000567 RID: 1383
		public int f000436;

		// Token: 0x04000568 RID: 1384
		public int f000437;

		// Token: 0x04000569 RID: 1385
		public int f000438;

		// Token: 0x0400056A RID: 1386
		public int f000439;

		// Token: 0x0400056B RID: 1387
		public int f00043a;

		// Token: 0x0400056C RID: 1388
		public int f00043b;

		// Token: 0x0400056D RID: 1389
		public int f00043c;

		// Token: 0x0400056E RID: 1390
		public int f00043d;

		// Token: 0x0400056F RID: 1391
		public int f00043e;

		// Token: 0x04000570 RID: 1392
		public int f00043f;

		// Token: 0x04000571 RID: 1393
		public int f000440;

		// Token: 0x04000572 RID: 1394
		public int f000441;

		// Token: 0x04000573 RID: 1395
		public int f000442;

		// Token: 0x04000574 RID: 1396
		public int f000443;

		// Token: 0x04000575 RID: 1397
		public int f000444;

		// Token: 0x04000576 RID: 1398
		public int f000445;

		// Token: 0x04000577 RID: 1399
		public int f000446;

		// Token: 0x04000578 RID: 1400
		public int f000447;

		// Token: 0x04000579 RID: 1401
		public int f000448;

		// Token: 0x0400057A RID: 1402
		public int f000449;

		// Token: 0x0400057B RID: 1403
		public int f00044a;

		// Token: 0x0400057C RID: 1404
		public int f00044b;

		// Token: 0x0400057D RID: 1405
		public int f00044c;

		// Token: 0x0400057E RID: 1406
		public int f00044d;

		// Token: 0x0400057F RID: 1407
		public int f00044e;

		// Token: 0x04000580 RID: 1408
		public int f00044f;

		// Token: 0x04000581 RID: 1409
		public int f000450;

		// Token: 0x04000582 RID: 1410
		public int f000451;

		// Token: 0x04000583 RID: 1411
		public int f000452;

		// Token: 0x04000584 RID: 1412
		public int f000453;

		// Token: 0x04000585 RID: 1413
		public int f000454;

		// Token: 0x04000586 RID: 1414
		public int f000455;

		// Token: 0x04000587 RID: 1415
		public int f000456;

		// Token: 0x04000588 RID: 1416
		public int f000457;

		// Token: 0x04000589 RID: 1417
		public int f000458;

		// Token: 0x0400058A RID: 1418
		public int f000459;

		// Token: 0x0400058B RID: 1419
		public int f00045a;

		// Token: 0x0400058C RID: 1420
		public int f00045b;

		// Token: 0x0400058D RID: 1421
		public int f00045c;

		// Token: 0x0400058E RID: 1422
		public int f00045d;

		// Token: 0x0400058F RID: 1423
		public int f00045e;

		// Token: 0x04000590 RID: 1424
		public int f00045f;

		// Token: 0x04000591 RID: 1425
		public int f000460;

		// Token: 0x04000592 RID: 1426
		public int f000461;

		// Token: 0x04000593 RID: 1427
		public int f000462;

		// Token: 0x04000594 RID: 1428
		public int f000463;

		// Token: 0x04000595 RID: 1429
		public int f000464;

		// Token: 0x04000596 RID: 1430
		public int f000465;

		// Token: 0x04000597 RID: 1431
		public int f000466;

		// Token: 0x04000598 RID: 1432
		public int f000467;

		// Token: 0x04000599 RID: 1433
		public int f000468;

		// Token: 0x0400059A RID: 1434
		public int f000469;

		// Token: 0x0400059B RID: 1435
		public int f00046a;

		// Token: 0x0400059C RID: 1436
		public int f00046b;

		// Token: 0x0400059D RID: 1437
		public int f00046c;

		// Token: 0x0400059E RID: 1438
		public int f00046d;

		// Token: 0x0400059F RID: 1439
		public int f00046e;

		// Token: 0x040005A0 RID: 1440
		public int f00046f;

		// Token: 0x040005A1 RID: 1441
		public int f000470;

		// Token: 0x040005A2 RID: 1442
		public int f000471;

		// Token: 0x040005A3 RID: 1443
		public int f000472;

		// Token: 0x040005A4 RID: 1444
		public int f000473;

		// Token: 0x040005A5 RID: 1445
		public int f000474;

		// Token: 0x040005A6 RID: 1446
		public int f000475;

		// Token: 0x040005A7 RID: 1447
		public int f000476;

		// Token: 0x040005A8 RID: 1448
		public int f000477;

		// Token: 0x040005A9 RID: 1449
		public int f000478;

		// Token: 0x040005AA RID: 1450
		public int f000479;

		// Token: 0x040005AB RID: 1451
		public int f00047a;

		// Token: 0x040005AC RID: 1452
		public int f00047b;

		// Token: 0x040005AD RID: 1453
		public int f00047c;

		// Token: 0x040005AE RID: 1454
		public int f00047d;

		// Token: 0x040005AF RID: 1455
		public int f00047e;

		// Token: 0x040005B0 RID: 1456
		public int f00047f;

		// Token: 0x040005B1 RID: 1457
		public int f000480;

		// Token: 0x040005B2 RID: 1458
		public int f000481;

		// Token: 0x040005B3 RID: 1459
		public int f000482;

		// Token: 0x040005B4 RID: 1460
		public int f000483;

		// Token: 0x040005B5 RID: 1461
		public int f000484;

		// Token: 0x040005B6 RID: 1462
		public int f000485;

		// Token: 0x040005B7 RID: 1463
		public int f000486;

		// Token: 0x040005B8 RID: 1464
		public int f000487;

		// Token: 0x040005B9 RID: 1465
		public int f000488;

		// Token: 0x040005BA RID: 1466
		public int f000489;

		// Token: 0x040005BB RID: 1467
		public int f00048a;

		// Token: 0x040005BC RID: 1468
		public int f00048b;

		// Token: 0x040005BD RID: 1469
		public int f00048c;

		// Token: 0x040005BE RID: 1470
		public int f00048d;

		// Token: 0x040005BF RID: 1471
		public int f00048e;

		// Token: 0x040005C0 RID: 1472
		public int f00048f;

		// Token: 0x040005C1 RID: 1473
		public int f000490;

		// Token: 0x040005C2 RID: 1474
		public int f000491;

		// Token: 0x040005C3 RID: 1475
		public int f000492;

		// Token: 0x040005C4 RID: 1476
		public int f000493;

		// Token: 0x040005C5 RID: 1477
		public int f000494;

		// Token: 0x040005C6 RID: 1478
		public int f000495;

		// Token: 0x040005C7 RID: 1479
		public int f000496;

		// Token: 0x040005C8 RID: 1480
		public int f000497;

		// Token: 0x040005C9 RID: 1481
		public int f000498;

		// Token: 0x040005CA RID: 1482
		public int f000499;

		// Token: 0x040005CB RID: 1483
		public int f00049a;

		// Token: 0x040005CC RID: 1484
		public int f00049b;

		// Token: 0x040005CD RID: 1485
		public int f00049c;

		// Token: 0x040005CE RID: 1486
		public int f00049d;

		// Token: 0x040005CF RID: 1487
		public int f00049e;

		// Token: 0x040005D0 RID: 1488
		public int f00049f;

		// Token: 0x040005D1 RID: 1489
		public int f0004a0;

		// Token: 0x040005D2 RID: 1490
		public int f0004a1;

		// Token: 0x040005D3 RID: 1491
		public int f0004a2;

		// Token: 0x040005D4 RID: 1492
		public int f0004a3;

		// Token: 0x040005D5 RID: 1493
		public int f0004a4;

		// Token: 0x040005D6 RID: 1494
		public int f0004a5;

		// Token: 0x040005D7 RID: 1495
		public int f0004a6;

		// Token: 0x040005D8 RID: 1496
		public int f0004a7;

		// Token: 0x040005D9 RID: 1497
		public int f0004a8;

		// Token: 0x040005DA RID: 1498
		public int f0004a9;

		// Token: 0x040005DB RID: 1499
		public int f0004aa;

		// Token: 0x040005DC RID: 1500
		public int f0004ab;

		// Token: 0x040005DD RID: 1501
		public int f0004ac;

		// Token: 0x040005DE RID: 1502
		public int f0004ad;

		// Token: 0x040005DF RID: 1503
		public int f0004ae;

		// Token: 0x040005E0 RID: 1504
		public int f0004af;

		// Token: 0x040005E1 RID: 1505
		public int f0004b0;

		// Token: 0x040005E2 RID: 1506
		public int f0004b1;

		// Token: 0x040005E3 RID: 1507
		public int f0004b2;

		// Token: 0x040005E4 RID: 1508
		public int f0004b3;

		// Token: 0x040005E5 RID: 1509
		public int f0004b4;

		// Token: 0x040005E6 RID: 1510
		public int f0004b5;

		// Token: 0x040005E7 RID: 1511
		public int f0004b6;

		// Token: 0x040005E8 RID: 1512
		internal static bool f00000d;
	}
}
