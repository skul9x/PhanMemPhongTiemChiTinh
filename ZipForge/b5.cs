using System;
using ComponentAce.Compression.Archiver;

// Token: 0x02000032 RID: 50
internal class b5
{
	// Token: 0x060001B9 RID: 441 RVA: 0x0000B638 File Offset: 0x0000A638
	public static bb a(EncryptionAlgorithm A_0, z A_1)
	{
		if (A_0 == EncryptionAlgorithm.PkzipClassic)
		{
			return new aq();
		}
		switch (A_0)
		{
		case EncryptionAlgorithm.Aes128:
			return new ce(128, 2, A_1.i());
		case EncryptionAlgorithm.Aes192:
			return new ce(192, 2, A_1.i());
		case EncryptionAlgorithm.Aes256:
			return new ce(256, 2, A_1.i());
		default:
			throw new Exception("Unknown encryption method");
		}
	}

	// Token: 0x060001BA RID: 442 RVA: 0x0000B6AC File Offset: 0x0000A6AC
	public static EncryptionAlgorithm a(z A_0)
	{
		if (!A_0.b(0))
		{
			return EncryptionAlgorithm.None;
		}
		bu bu = A_0.ai().a(39169) as bu;
		if (bu == null)
		{
			return EncryptionAlgorithm.PkzipClassic;
		}
		int num = bu.f();
		if (num == 128)
		{
			return EncryptionAlgorithm.Aes128;
		}
		if (num == 192)
		{
			return EncryptionAlgorithm.Aes192;
		}
		if (num != 256)
		{
			throw new Exception("AES encryption strength specified in extra field is incorrect");
		}
		return EncryptionAlgorithm.Aes256;
	}

	// Token: 0x060001BB RID: 443 RVA: 0x0000B71C File Offset: 0x0000A71C
	public static bool a(EncryptionAlgorithm A_0)
	{
		return A_0 == EncryptionAlgorithm.Aes128 || A_0 == EncryptionAlgorithm.Aes192 || A_0 == EncryptionAlgorithm.Aes256;
	}
}
