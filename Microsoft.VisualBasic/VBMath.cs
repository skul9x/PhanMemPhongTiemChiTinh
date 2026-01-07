using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               The VbMath module contains procedures used to perform mathematical operations. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020000DA RID: 218
	[StandardModule]
	public sealed class VBMath
	{
		/// <summary>
		///               Returns a random number of type Single.
		///           </summary>
		/// <returns>
		///               If number is less than zero, Rnd generates the same number every time, using <paramref name="Number" /> as the seed. If number is greater than zero, Rnd generates the next random number in the sequence. If number is equal to zero, Rnd generates the most recently generated number. If number is not supplied, Rnd generates the next random number in the sequence.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000826 RID: 2086 RVA: 0x0003DBB4 File Offset: 0x0003CBB4
		public static float Rnd()
		{
			return VBMath.Rnd(1f);
		}

		/// <summary>
		///               Returns a random number of type Single.
		///           </summary>
		/// <returns>
		///               If number is less than zero, Rnd generates the same number every time, using <paramref name="Number" /> as the seed. If number is greater than zero, Rnd generates the next random number in the sequence. If number is equal to zero, Rnd generates the most recently generated number. If number is not supplied, Rnd generates the next random number in the sequence.
		///           </returns>
		/// <param name="Number">
		///               Optional. A Single value or any valid Single expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000827 RID: 2087 RVA: 0x0003DBCC File Offset: 0x0003CBCC
		public static float Rnd(float Number)
		{
			ProjectData projectData = ProjectData.GetProjectData();
			int num = projectData.m_rndSeed;
			if ((double)Number != 0.0)
			{
				if ((double)Number < 0.0)
				{
					num = BitConverter.ToInt32(BitConverter.GetBytes(Number), 0);
					long num2 = (long)num;
					num2 &= (long)((ulong)-1);
					num = checked((int)(num2 + (num2 >> 24) & 16777215L));
				}
				num = checked((int)(unchecked((long)num) * 1140671485L + 12820163L & 16777215L));
			}
			projectData.m_rndSeed = num;
			return (float)num / 16777216f;
		}

		/// <summary>
		///               Initializes the random-number generator.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000828 RID: 2088 RVA: 0x0003DC4C File Offset: 0x0003CC4C
		public static void Randomize()
		{
			ProjectData projectData = ProjectData.GetProjectData();
			float timer = VBMath.GetTimer();
			int num = projectData.m_rndSeed;
			int num2 = BitConverter.ToInt32(BitConverter.GetBytes(timer), 0);
			num2 = ((num2 & 65535) ^ num2 >> 16) << 8;
			num = ((num & -16776961) | num2);
			projectData.m_rndSeed = num;
		}

		/// <summary>
		///               Initializes the random-number generator.
		///           </summary>
		/// <param name="Number">
		///               Optional. An Object or any valid numeric expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000829 RID: 2089 RVA: 0x0003DC9C File Offset: 0x0003CC9C
		public static void Randomize(double Number)
		{
			ProjectData projectData = ProjectData.GetProjectData();
			int num = projectData.m_rndSeed;
			int num2;
			if (BitConverter.IsLittleEndian)
			{
				num2 = BitConverter.ToInt32(BitConverter.GetBytes(Number), 4);
			}
			else
			{
				num2 = BitConverter.ToInt32(BitConverter.GetBytes(Number), 0);
			}
			num2 = ((num2 & 65535) ^ num2 >> 16) << 8;
			num = ((num & -16776961) | num2);
			projectData.m_rndSeed = num;
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x0003DCFC File Offset: 0x0003CCFC
		private static float GetTimer()
		{
			DateTime now = DateTime.Now;
			return (float)((double)(checked((60 * now.Hour + now.Minute) * 60 + now.Second)) + (double)now.Millisecond / 1000.0);
		}
	}
}
