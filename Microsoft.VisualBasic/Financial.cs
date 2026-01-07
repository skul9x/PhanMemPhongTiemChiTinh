using System;
using System.Threading;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               The Financial module contains procedures used to perform financial operations. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000044 RID: 68
	[StandardModule]
	public sealed class Financial
	{
		/// <summary>
		///               Returns a Double specifying the depreciation of an asset for a specific time period using the double-declining balance method or some other method you specify.
		///           </summary>
		/// <returns>
		///               Returns a Double specifying the depreciation of an asset for a specific time period using the double-declining balance method or some other method you specify.
		///           </returns>
		/// <param name="Cost">
		///               Required. Double specifying initial cost of the asset.
		///           </param>
		/// <param name="Salvage">
		///               Required. Double specifying value of the asset at the end of its useful life.
		///           </param>
		/// <param name="Life">
		///               Required. Double specifying length of useful life of the asset.
		///           </param>
		/// <param name="Period">
		///               Required. Double specifying period for which asset depreciation is calculated.
		///           </param>
		/// <param name="Factor">
		///               Optional. Double specifying rate at which the balance declines. If omitted, 2 (double-declining method) is assumed.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060002DE RID: 734 RVA: 0x0000EAD4 File Offset: 0x0000DAD4
		public static double DDB(double Cost, double Salvage, double Life, double Period, double Factor = 2.0)
		{
			if (Factor > 0.0)
			{
				if (Salvage >= 0.0)
				{
					if (Period > 0.0)
					{
						if (Period <= Life)
						{
							if (Cost <= 0.0)
							{
								return 0.0;
							}
							if (Life < 2.0)
							{
								return Cost - Salvage;
							}
							if (Life == 2.0 && Period > 1.0)
							{
								return 0.0;
							}
							if (Life == 2.0 && Period <= 1.0)
							{
								return Cost - Salvage;
							}
							double num;
							double num2;
							if (Period > 1.0)
							{
								num = (Life - Factor) / Life;
								double y = Period - 1.0;
								num2 = Factor * Cost / Life * Math.Pow(num, y);
								double num3 = Cost * (1.0 - Math.Pow(num, Period));
								double num4 = num3 - Cost + Salvage;
								if (num4 > 0.0)
								{
									num2 -= num4;
								}
								double result;
								if (num2 >= 0.0)
								{
									result = num2;
								}
								else
								{
									result = 0.0;
								}
								return result;
							}
							num2 = Cost * Factor / Life;
							num = Cost - Salvage;
							if (num2 > num)
							{
								return num;
							}
							return num2;
						}
					}
				}
			}
			throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
			{
				"Factor"
			}));
		}

		/// <summary>
		///               Returns a Double specifying the future value of an annuity based on periodic, fixed payments and a fixed interest rate.
		///           </summary>
		/// <returns>
		///               Returns a Double specifying the future value of an annuity based on periodic, fixed payments and a fixed interest rate.
		///           </returns>
		/// <param name="Rate">
		///               Required. Double specifying interest rate per period. For example, if you get a car loan at an annual percentage rate (APR) of 10 percent and make monthly payments, the rate per period is 0.1/12, or 0.0083.
		///           </param>
		/// <param name="NPer">
		///               Required. Double specifying total number of payment periods in the annuity. For example, if you make monthly payments on a four-year car loan, your loan has a total of 4 x 12 (or 48) payment periods.
		///           </param>
		/// <param name="Pmt">
		///               Required. Double specifying payment to be made each period. Payments usually contain principal and interest that doesn't change over the life of the annuity.
		///           </param>
		/// <param name="PV">
		///               Optional. Double specifying present value (or lump sum) of a series of future payments. For example, when you borrow money to buy a car, the loan amount is the present value to the lender of the monthly car payments you will make. If omitted, 0 is assumed.
		///           </param>
		/// <param name="Due">
		///               Optional. Object of type DueDate Enumeration that specifies when payments are due. This argument must be either DueDate.EndOfPeriod if payments are due at the end of the payment period, or DueDate.BegOfPeriod if payments are due at the beginning of the period. If omitted, DueDate.EndOfPeriod is assumed.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060002DF RID: 735 RVA: 0x0000EC24 File Offset: 0x0000DC24
		public static double FV(double Rate, double NPer, double Pmt, double PV = 0.0, DueDate Due = DueDate.EndOfPeriod)
		{
			return Financial.FV_Internal(Rate, NPer, Pmt, PV, Due);
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0000EC3C File Offset: 0x0000DC3C
		private static double FV_Internal(double Rate, double NPer, double Pmt, double PV = 0.0, DueDate Due = DueDate.EndOfPeriod)
		{
			if (Rate == 0.0)
			{
				return -PV - Pmt * NPer;
			}
			double num;
			if (Due != DueDate.EndOfPeriod)
			{
				num = 1.0 + Rate;
			}
			else
			{
				num = 1.0;
			}
			double x = 1.0 + Rate;
			double num2 = Math.Pow(x, NPer);
			return -PV * num2 - Pmt / Rate * num * (num2 - 1.0);
		}

		/// <summary>
		///               Returns a Double specifying the interest payment for a given period of an annuity based on periodic, fixed payments and a fixed interest rate.
		///           </summary>
		/// <returns>
		///               Returns a Double specifying the interest payment for a given period of an annuity based on periodic, fixed payments and a fixed interest rate.
		///           </returns>
		/// <param name="Rate">
		///               Required. Double specifying interest rate per period. For example, if you get a car loan at an annual percentage rate (APR) of 10 percent and make monthly payments, the rate per period is 0.1/12, or 0.0083.
		///           </param>
		/// <param name="Per">
		///               Required. Double specifying payment period in the range 1 through <paramref name="NPer" />.
		///           </param>
		/// <param name="NPer">
		///               Required. Double specifying total number of payment periods in the annuity. For example, if you make monthly payments on a four-year car loan, your loan has a total of 4 x 12 (or 48) payment periods.
		///           </param>
		/// <param name="PV">
		///               Required. Double specifying present value, or value today, of a series of future payments or receipts. For example, when you borrow money to buy a car, the loan amount is the present value to the lender of the monthly car payments you will make.
		///           </param>
		/// <param name="FV">
		///               Optional. Double specifying future value or cash balance you want after you've made the final payment. For example, the future value of a loan is $0 because that's its value after the final payment. However, if you want to save $50,000 over 18 years for your child's education, then $50,000 is the future value. If omitted, 0 is assumed.
		///           </param>
		/// <param name="Due">
		///               Optional. Object of type DueDate Enumeration that specifies when payments are due. This argument must be either DueDate.EndOfPeriod if payments are due at the end of the payment period, or DueDate.BegOfPeriod if payments are due at the beginning of the period. If omitted, DueDate.EndOfPeriod is assumed.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060002E1 RID: 737 RVA: 0x0000ECA4 File Offset: 0x0000DCA4
		public static double IPmt(double Rate, double Per, double NPer, double PV, double FV = 0.0, DueDate Due = DueDate.EndOfPeriod)
		{
			double num;
			if (Due != DueDate.EndOfPeriod)
			{
				num = 2.0;
			}
			else
			{
				num = 1.0;
			}
			if (Per <= 0.0 || Per >= NPer + 1.0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Per"
				}));
			}
			if (Due != DueDate.EndOfPeriod && Per == 1.0)
			{
				return 0.0;
			}
			double num2 = Financial.PMT_Internal(Rate, NPer, PV, FV, Due);
			if (Due != DueDate.EndOfPeriod)
			{
				PV += num2;
			}
			double num3 = Financial.FV_Internal(Rate, Per - num, num2, PV, DueDate.EndOfPeriod);
			return num3 * Rate;
		}

		/// <summary>
		///               Returns a Double specifying the internal rate of return for a series of periodic cash flows (payments and receipts).
		///           </summary>
		/// <returns>
		///               Returns a Double specifying the internal rate of return for a series of periodic cash flows (payments and receipts).
		///           </returns>
		/// <param name="ValueArray">
		///               Required. Array of Double specifying cash flow values. The array must contain at least one negative value (a payment) and one positive value (a receipt).
		///           </param>
		/// <param name="Guess">
		///               Optional. Object specifying value you estimate will be returned by IRR. If omitted, <paramref name="Guess" /> is 0.1 (10 percent).
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060002E2 RID: 738 RVA: 0x0000ED4C File Offset: 0x0000DD4C
		public static double IRR(ref double[] ValueArray, double Guess = 0.1)
		{
			int upperBound;
			try
			{
				upperBound = ValueArray.GetUpperBound(0);
			}
			catch (StackOverflowException ex)
			{
				throw ex;
			}
			catch (OutOfMemoryException ex2)
			{
				throw ex2;
			}
			catch (ThreadAbortException ex3)
			{
				throw ex3;
			}
			catch (Exception)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"ValueArray"
				}));
			}
			int num = checked(upperBound + 1);
			if (Guess <= -1.0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Guess"
				}));
			}
			if (num <= 1)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"ValueArray"
				}));
			}
			double num2;
			if (ValueArray[0] > 0.0)
			{
				num2 = ValueArray[0];
			}
			else
			{
				num2 = -ValueArray[0];
			}
			int num3 = 0;
			int num4 = upperBound;
			int i;
			for (i = num3; i <= num4; i = checked(i + 1))
			{
				if (ValueArray[i] > num2)
				{
					num2 = ValueArray[i];
				}
				else if (-ValueArray[i] > num2)
				{
					num2 = -ValueArray[i];
				}
			}
			double num5 = num2 * 1E-07 * 0.01;
			double num6 = Guess;
			double num7 = Financial.OptPV2(ref ValueArray, num6);
			double num8;
			if (num7 > 0.0)
			{
				num8 = num6 + 1E-05;
			}
			else
			{
				num8 = num6 - 1E-05;
			}
			if (num8 <= -1.0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Rate"
				}));
			}
			double num9 = Financial.OptPV2(ref ValueArray, num8);
			i = 0;
			for (;;)
			{
				if (num9 == num7)
				{
					if (num8 > num6)
					{
						num6 -= 1E-05;
					}
					else
					{
						num6 += 1E-05;
					}
					num7 = Financial.OptPV2(ref ValueArray, num6);
					if (num9 == num7)
					{
						break;
					}
				}
				num6 = num8 - (num8 - num6) * num9 / (num9 - num7);
				if (num6 <= -1.0)
				{
					num6 = (num8 - 1.0) * 0.5;
				}
				num7 = Financial.OptPV2(ref ValueArray, num6);
				if (num6 > num8)
				{
					num2 = num6 - num8;
				}
				else
				{
					num2 = num8 - num6;
				}
				double num10;
				if (num7 > 0.0)
				{
					num10 = num7;
				}
				else
				{
					num10 = -num7;
				}
				if (num10 < num5 && num2 < 1E-07)
				{
					return num6;
				}
				num2 = num7;
				num7 = num9;
				num9 = num2;
				num2 = num6;
				num6 = num8;
				num8 = num2;
				checked
				{
					i++;
					if (i > 39)
					{
						goto Block_17;
					}
				}
			}
			throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue"));
			Block_17:
			throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue"));
		}

		/// <summary>
		///               Returns a Double specifying the modified internal rate of return for a series of periodic cash flows (payments and receipts).
		///           </summary>
		/// <returns>
		///               Returns a Double specifying the modified internal rate of return for a series of periodic cash flows (payments and receipts).
		///           </returns>
		/// <param name="ValueArray">
		///               Required. Array of Double specifying cash-flow values. The array must contain at least one negative value (a payment) and one positive value (a receipt).
		///           </param>
		/// <param name="FinanceRate">
		///               Required. Double specifying interest rate paid as the cost of financing.
		///           </param>
		/// <param name="ReinvestRate">
		///               Required. Double specifying interest rate received on gains from cash reinvestment.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060002E3 RID: 739 RVA: 0x0000EFEC File Offset: 0x0000DFEC
		public static double MIRR(ref double[] ValueArray, double FinanceRate, double ReinvestRate)
		{
			if (ValueArray.Rank != 1)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_RankEQOne1", new string[]
				{
					"ValueArray"
				}));
			}
			int num = 0;
			int upperBound = ValueArray.GetUpperBound(0);
			int num2 = checked(upperBound - num + 1);
			if (FinanceRate == -1.0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"FinanceRate"
				}));
			}
			if (ReinvestRate == -1.0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"ReinvestRate"
				}));
			}
			if (num2 <= 1)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"ValueArray"
				}));
			}
			double num3 = Financial.LDoNPV(FinanceRate, ref ValueArray, -1);
			if (num3 == 0.0)
			{
				throw new DivideByZeroException(Utils.GetResourceString("Financial_CalcDivByZero"));
			}
			double num4 = Financial.LDoNPV(ReinvestRate, ref ValueArray, 1);
			double num5 = ReinvestRate + 1.0;
			double y = (double)num2;
			double num6 = -num4 * Math.Pow(num5, y) / (num3 * (FinanceRate + 1.0));
			if (num6 < 0.0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue"));
			}
			num5 = 1.0 / ((double)num2 - 1.0);
			return Math.Pow(num6, num5) - 1.0;
		}

		/// <summary>
		///               Returns a Double specifying the number of periods for an annuity based on periodic fixed payments and a fixed interest rate.
		///           </summary>
		/// <returns>
		///               Returns a Double specifying the number of periods for an annuity based on periodic fixed payments and a fixed interest rate.
		///           </returns>
		/// <param name="Rate">
		///               Required. Double specifying interest rate per period. For example, if you get a car loan at an annual percentage rate (APR) of 10 percent and make monthly payments, the rate per period is 0.1/12, or 0.0083.
		///           </param>
		/// <param name="Pmt">
		///               Required. Double specifying payment to be made each period. Payments usually contain principal and interest that does not change over the life of the annuity.
		///           </param>
		/// <param name="PV">
		///               Required. Double specifying present value, or value today, of a series of future payments or receipts. For example, when you borrow money to buy a car, the loan amount is the present value to the lender of the monthly car payments you will make.
		///           </param>
		/// <param name="FV">
		///               Optional. Double specifying future value or cash balance you want after you have made the final payment. For example, the future value of a loan is $0 because that is its value after the final payment. However, if you want to save $50,000 over 18 years for your child's education, then $50,000 is the future value. If omitted, 0 is assumed.
		///           </param>
		/// <param name="Due">
		///               Optional. Object of type DueDate Enumeration that specifies when payments are due. This argument must be either DueDate.EndOfPeriod if payments are due at the end of the payment period, or DueDate.BegOfPeriod if payments are due at the beginning of the period. If omitted, DueDate.EndOfPeriod is assumed.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060002E4 RID: 740 RVA: 0x0000F168 File Offset: 0x0000E168
		public static double NPer(double Rate, double Pmt, double PV, double FV = 0.0, DueDate Due = DueDate.EndOfPeriod)
		{
			if (Rate <= -1.0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Rate"
				}));
			}
			if (Rate != 0.0)
			{
				double num;
				if (Due != DueDate.EndOfPeriod)
				{
					num = Pmt * (1.0 + Rate) / Rate;
				}
				else
				{
					num = Pmt / Rate;
				}
				double num2 = -FV + num;
				double num3 = PV + num;
				if (num2 < 0.0 && num3 < 0.0)
				{
					num2 = -1.0 * num2;
					num3 = -1.0 * num3;
				}
				else if (num2 <= 0.0 || num3 <= 0.0)
				{
					throw new ArgumentException(Utils.GetResourceString("Financial_CannotCalculateNPer"));
				}
				double d = Rate + 1.0;
				return (Math.Log(num2) - Math.Log(num3)) / Math.Log(d);
			}
			if (Pmt == 0.0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Pmt"
				}));
			}
			return -(PV + FV) / Pmt;
		}

		/// <summary>
		///               Returns a Double specifying the net present value of an investment based on a series of periodic cash flows (payments and receipts) and a discount rate.
		///           </summary>
		/// <returns>
		///               Returns a Double specifying the net present value of an investment based on a series of periodic cash flows (payments and receipts) and a discount rate.
		///           </returns>
		/// <param name="Rate">
		///               Required. Double specifying discount rate over the length of the period, expressed as a decimal.
		///           </param>
		/// <param name="ValueArray">
		///               Required. Array of Double specifying cash flow values. The array must contain at least one negative value (a payment) and one positive value (a receipt).
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060002E5 RID: 741 RVA: 0x0000F284 File Offset: 0x0000E284
		public static double NPV(double Rate, ref double[] ValueArray)
		{
			if (ValueArray == null)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidNullValue1", new string[]
				{
					"ValueArray"
				}));
			}
			if (ValueArray.Rank != 1)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_RankEQOne1", new string[]
				{
					"ValueArray"
				}));
			}
			int num = 0;
			int upperBound = ValueArray.GetUpperBound(0);
			int num2 = checked(upperBound - num + 1);
			if (Rate == -1.0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Rate"
				}));
			}
			if (num2 < 1)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"ValueArray"
				}));
			}
			return Financial.LDoNPV(Rate, ref ValueArray, 0);
		}

		/// <summary>
		///               Returns a Double specifying the payment for an annuity based on periodic, fixed payments and a fixed interest rate.
		///           </summary>
		/// <returns>
		///               Returns a Double specifying the payment for an annuity based on periodic, fixed payments and a fixed interest rate.
		///           </returns>
		/// <param name="Rate">
		///               Required. Double specifies the interest rate per period. For example, if you get a car loan at an annual percentage rate (APR) of 10 percent and make monthly payments, the rate per period is 0.1/12, or 0.0083.
		///           </param>
		/// <param name="NPer">
		///               Required. Double specifies the total number of payment periods in the annuity. For example, if you make monthly payments on a four-year car loan, your loan has a total of 4 × 12 (or 48) payment periods.
		///           </param>
		/// <param name="PV">
		///               Required. Double specifies the present value (or lump sum) that a series of payments to be paid in the future is worth now. For example, when you borrow money to buy a car, the loan amount is the present value to the lender of the monthly car payments you will make.
		///           </param>
		/// <param name="FV">
		///               Optional. Double specifying future value or cash balance you want after you have made the final payment. For example, the future value of a loan is $0 because that is its value after the final payment. However, if you want to save $50,000 during 18 years for your child's education, then $50,000 is the future value. If omitted, 0 is assumed.
		///           </param>
		/// <param name="Due">
		///               Optional. Object of type DueDate Enumeration that specifies when payments are due. This argument must be either DueDate.EndOfPeriod if payments are due at the end of the payment period, or DueDate.BegOfPeriod if payments are due at the beginning of the period. If omitted, DueDate.EndOfPeriod is assumed.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060002E6 RID: 742 RVA: 0x0000F358 File Offset: 0x0000E358
		public static double Pmt(double Rate, double NPer, double PV, double FV = 0.0, DueDate Due = DueDate.EndOfPeriod)
		{
			return Financial.PMT_Internal(Rate, NPer, PV, FV, Due);
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000F370 File Offset: 0x0000E370
		private static double PMT_Internal(double Rate, double NPer, double PV, double FV = 0.0, DueDate Due = DueDate.EndOfPeriod)
		{
			if (NPer == 0.0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"NPer"
				}));
			}
			if (Rate == 0.0)
			{
				return (-FV - PV) / NPer;
			}
			double num;
			if (Due != DueDate.EndOfPeriod)
			{
				num = 1.0 + Rate;
			}
			else
			{
				num = 1.0;
			}
			double x = Rate + 1.0;
			double num2 = Math.Pow(x, NPer);
			return (-FV - PV * num2) / (num * (num2 - 1.0)) * Rate;
		}

		/// <summary>
		///               Returns a Double specifying the principal payment for a given period of an annuity based on periodic fixed payments and a fixed interest rate.
		///           </summary>
		/// <returns>
		///               Returns a Double specifying the principal payment for a given period of an annuity based on periodic fixed payments and a fixed interest rate.
		///           </returns>
		/// <param name="Rate">
		///               Required. Double specifies the interest rate per period. For example, if you get a car loan at an annual percentage rate (APR) of 10 percent and make monthly payments, the rate per period is 0.1/12, or 0.0083.
		///           </param>
		/// <param name="Per">
		///               Required. Double specifies the payment period in the range 1 through <paramref name="NPer" />.
		///           </param>
		/// <param name="NPer">
		///               Required. Double specifies the total number of payment periods in the annuity. For example, if you make monthly payments on a four-year car loan, your loan has a total of 4 x 12 (or 48) payment periods.
		///           </param>
		/// <param name="PV">
		///               Required. Double specifies the current value of a series of future payments or receipts. For example, when you borrow money to buy a car, the loan amount is the present value to the lender of the monthly car payments you will make.
		///           </param>
		/// <param name="FV">
		///               Optional. Double specifying future value or cash balance you want after you have made the final payment. For example, the future value of a loan is $0 because that is its value after the final payment. However, if you want to save $50,000 over 18 years for your child's education, then $50,000 is the future value. If omitted, 0 is assumed.
		///           </param>
		/// <param name="Due">
		///               Optional. Object of type DueDate Enumeration that specifies when payments are due. This argument must be either DueDate.EndOfPeriod if payments are due at the end of the payment period, or DueDate.BegOfPeriod if payments are due at the beginning of the period. If omitted, DueDate.EndOfPeriod is assumed.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060002E8 RID: 744 RVA: 0x0000F408 File Offset: 0x0000E408
		public static double PPmt(double Rate, double Per, double NPer, double PV, double FV = 0.0, DueDate Due = DueDate.EndOfPeriod)
		{
			if (Per <= 0.0 || Per >= NPer + 1.0)
			{
				throw new ArgumentException(Utils.GetResourceString("PPMT_PerGT0AndLTNPer", new string[]
				{
					"Per"
				}));
			}
			double num = Financial.PMT_Internal(Rate, NPer, PV, FV, Due);
			double num2 = Financial.IPmt(Rate, Per, NPer, PV, FV, Due);
			return num - num2;
		}

		/// <summary>
		///               Returns a Double specifying the present value of an annuity based on periodic, fixed payments to be paid in the future and a fixed interest rate.
		///           </summary>
		/// <returns>
		///               Returns a Double specifying the present value of an annuity based on periodic, fixed payments to be paid in the future and a fixed interest rate.
		///           </returns>
		/// <param name="Rate">
		///               Required. Double specifies the interest rate per period. For example, if you get a car loan at an annual percentage rate (APR) of 10 percent and make monthly payments, the rate per period is 0.1/12, or 0.0083.
		///           </param>
		/// <param name="NPer">
		///               Required. Double specifies the total number of payment periods in the annuity. For example, if you make monthly payments on a four-year car loan, your loan has 4 x 12 (or 48) payment periods.
		///           </param>
		/// <param name="Pmt">
		///               Required. Double specifies the payment to be made each period. Payments usually contain principal and interest that does not change during the life of the annuity.
		///           </param>
		/// <param name="FV">
		///               Optional. Double specifies the future value or cash balance you want after you make the final payment. For example, the future value of a loan is $0 because that is its value after the final payment. However, if you want to save $50,000 over 18 years for your child's education, then $50,000 is the future value. If omitted, 0 is assumed.
		///           </param>
		/// <param name="Due">
		///               Optional. Object of type DueDate Enumeration that specifies when payments are due. This argument must be either DueDate.EndOfPeriod if payments are due at the end of the payment period, or DueDate.BegOfPeriod if payments are due at the beginning of the period. If omitted, DueDate.EndOfPeriod is assumed.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060002E9 RID: 745 RVA: 0x0000F470 File Offset: 0x0000E470
		public static double PV(double Rate, double NPer, double Pmt, double FV = 0.0, DueDate Due = DueDate.EndOfPeriod)
		{
			if (Rate == 0.0)
			{
				return -FV - Pmt * NPer;
			}
			double num;
			if (Due != DueDate.EndOfPeriod)
			{
				num = 1.0 + Rate;
			}
			else
			{
				num = 1.0;
			}
			double x = 1.0 + Rate;
			double num2 = Math.Pow(x, NPer);
			return -(FV + Pmt * num * ((num2 - 1.0) / Rate)) / num2;
		}

		/// <summary>
		///               Returns a Double specifying the interest rate per period for an annuity.
		///           </summary>
		/// <returns>
		///               Returns a Double specifying the interest rate per period for an annuity.
		///           </returns>
		/// <param name="NPer">
		///               Required. Double specifies the total number of payment periods in the annuity. For example, if you make monthly payments on a four-year car loan, your loan has a total of 4 * 12 (or 48) payment periods.
		///           </param>
		/// <param name="Pmt">
		///               Required. Double specifies the payment to be made each period. Payments usually contain principal and interest that doesn't change over the life of the annuity.
		///           </param>
		/// <param name="PV">
		///               Required. Double specifies the present value, or value today, of a series of future payments or receipts. For example, when you borrow money to buy a car, the loan amount is the present value to the lender of the monthly car payments you will make.
		///           </param>
		/// <param name="FV">
		///               Optional. Double specifies the future value or cash balance you want after you make the final payment. For example, the future value of a loan is $0 because that is its value after the final payment. However, if you want to save $50,000 over 18 years for your child's education, then $50,000 is the future value. If omitted, 0 is assumed.
		///           </param>
		/// <param name="Due">
		///               Optional. Object of type DueDate Enumeration that specifies when payments are due. This argument must be either DueDate.EndOfPeriod if payments are due at the end of the payment period, or DueDate.BegOfPeriod if payments are due at the beginning of the period. If omitted, DueDate.EndOfPeriod is assumed.
		///           </param>
		/// <param name="Guess">
		///               Optional. Double specifying value you estimate is returned by Rate. If omitted, <paramref name="Guess" /> is 0.1 (10 percent).
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060002EA RID: 746 RVA: 0x0000F4D8 File Offset: 0x0000E4D8
		public static double Rate(double NPer, double Pmt, double PV, double FV = 0.0, DueDate Due = DueDate.EndOfPeriod, double Guess = 0.1)
		{
			if (NPer <= 0.0)
			{
				throw new ArgumentException(Utils.GetResourceString("Rate_NPerMustBeGTZero"));
			}
			double num = Guess;
			double num2 = Financial.LEvalRate(num, NPer, Pmt, PV, FV, Due);
			double num3;
			if (num2 > 0.0)
			{
				num3 = num / 2.0;
			}
			else
			{
				num3 = num * 2.0;
			}
			double num4 = Financial.LEvalRate(num3, NPer, Pmt, PV, FV, Due);
			int num5 = 0;
			for (;;)
			{
				if (num4 == num2)
				{
					if (num3 > num)
					{
						num -= 1E-05;
					}
					else
					{
						num -= -1E-05;
					}
					num2 = Financial.LEvalRate(num, NPer, Pmt, PV, FV, Due);
					if (num4 == num2)
					{
						break;
					}
				}
				num = num3 - (num3 - num) * num4 / (num4 - num2);
				num2 = Financial.LEvalRate(num, NPer, Pmt, PV, FV, Due);
				if (Math.Abs(num2) < 1E-07)
				{
					return num;
				}
				double num6 = num2;
				num2 = num4;
				num4 = num6;
				num6 = num;
				num = num3;
				num3 = num6;
				checked
				{
					num5++;
					if (num5 > 39)
					{
						goto Block_7;
					}
				}
			}
			throw new ArgumentException(Utils.GetResourceString("Financial_CalcDivByZero"));
			Block_7:
			throw new ArgumentException(Utils.GetResourceString("Financial_CannotCalculateRate"));
		}

		/// <summary>
		///               Returns a Double specifying the straight-line depreciation of an asset for a single period.
		///           </summary>
		/// <returns>
		///               Returns a Double specifying the straight-line depreciation of an asset for a single period.
		///           </returns>
		/// <param name="Cost">
		///               Required. Double specifying initial cost of the asset.
		///           </param>
		/// <param name="Salvage">
		///               Required. Double specifying value of the asset at the end of its useful life.
		///           </param>
		/// <param name="Life">
		///               Required. Double specifying length of the useful life of the asset.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060002EB RID: 747 RVA: 0x0000F5E8 File Offset: 0x0000E5E8
		public static double SLN(double Cost, double Salvage, double Life)
		{
			if (Life == 0.0)
			{
				throw new ArgumentException(Utils.GetResourceString("Financial_LifeNEZero"));
			}
			return (Cost - Salvage) / Life;
		}

		/// <summary>
		///               Returns a Double specifying the sum-of-years digits depreciation of an asset for a specified period.
		///           </summary>
		/// <returns>
		///               Returns a Double specifying the sum-of-years digits depreciation of an asset for a specified period.
		///           </returns>
		/// <param name="Cost">
		///               Required. Double specifying the initial cost of the asset.
		///           </param>
		/// <param name="Salvage">
		///               Required. Double specifying the value of the asset at the end of its useful life.
		///           </param>
		/// <param name="Life">
		///               Required. Double specifying the length of the useful life of the asset.
		///           </param>
		/// <param name="Period">
		///               Required. Double specifying the period for which asset depreciation is calculated.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060002EC RID: 748 RVA: 0x0000F618 File Offset: 0x0000E618
		public static double SYD(double Cost, double Salvage, double Life, double Period)
		{
			if (Salvage < 0.0)
			{
				throw new ArgumentException(Utils.GetResourceString("Financial_ArgGEZero1", new string[]
				{
					"Salvage"
				}));
			}
			if (Period > Life)
			{
				throw new ArgumentException(Utils.GetResourceString("Financial_PeriodLELife"));
			}
			if (Period <= 0.0)
			{
				throw new ArgumentException(Utils.GetResourceString("Financial_ArgGTZero1", new string[]
				{
					"Period"
				}));
			}
			double num = (Cost - Salvage) / (Life * (Life + 1.0));
			return num * (Life + 1.0 - Period) * 2.0;
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0000F6BC File Offset: 0x0000E6BC
		private static double LEvalRate(double Rate, double NPer, double Pmt, double PV, double dFv, DueDate Due)
		{
			if (Rate == 0.0)
			{
				return PV + Pmt * NPer + dFv;
			}
			double x = Rate + 1.0;
			double num = Math.Pow(x, NPer);
			double num2;
			if (Due != DueDate.EndOfPeriod)
			{
				num2 = 1.0 + Rate;
			}
			else
			{
				num2 = 1.0;
			}
			return PV * num + Pmt * num2 * (num - 1.0) / Rate + dFv;
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000F728 File Offset: 0x0000E728
		private static double LDoNPV(double Rate, ref double[] ValueArray, int iWNType)
		{
			bool flag = iWNType < 0;
			bool flag2 = iWNType > 0;
			double num = 1.0;
			double num2 = 0.0;
			int num3 = 0;
			int upperBound = ValueArray.GetUpperBound(0);
			int num4 = num3;
			int num5 = upperBound;
			for (int i = num4; i <= num5; i = checked(i + 1))
			{
				double num6 = ValueArray[i];
				num += num * Rate;
				if ((!flag || num6 <= 0.0) && (!flag2 || num6 >= 0.0))
				{
					num2 += num6 / num;
				}
			}
			return num2;
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000F7B0 File Offset: 0x0000E7B0
		private static double OptPV2(ref double[] ValueArray, double Guess = 0.1)
		{
			int num = 0;
			int upperBound = ValueArray.GetUpperBound(0);
			double num2 = 0.0;
			double num3 = 1.0 + Guess;
			checked
			{
				while (num <= upperBound && ValueArray[num] == 0.0)
				{
					num++;
				}
				int num4 = upperBound;
				int num5 = num;
				for (int i = num4; i >= num5; i += -1)
				{
					num2 /= num3;
					unchecked
					{
						num2 += ValueArray[i];
					}
				}
				return num2;
			}
		}

		// Token: 0x04000190 RID: 400
		private const double cnL_IT_STEP = 1E-05;

		// Token: 0x04000191 RID: 401
		private const double cnL_IT_EPSILON = 1E-07;
	}
}
