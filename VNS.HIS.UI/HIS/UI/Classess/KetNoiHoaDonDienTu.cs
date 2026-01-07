using System;
using System.Collections.Generic;
using System.Data;
using VMS.API.Binding.Class;
using VMS.API.Binding.InvoiceTranfer;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Classess
{
	// Token: 0x02000006 RID: 6
	public class KetNoiHoaDonDienTu
	{
		// Token: 0x06000011 RID: 17 RVA: 0x000043B4 File Offset: 0x000025B4
		private InvoiceInfo CreateInvoiceInfo()
		{
			string invoiceType = null;
			string templateCode = null;
			string invoiceSeries = null;
			string currencyCode = null;
			string adjustmentType = null;
			string invoiceNote = null;
			string originalInvoiceId = null;
			string adjustmentInvoiceType = null;
			string originalInvoiceIssueDate = null;
			string additionalReferenceDesc = null;
			string additionalReferenceDate = null;
			string paymentStatus = null;
			string paymentType = null;
			string paymentTypeName = null;
			string cusGetInvoiceRight = null;
			string buyerIdType = null;
			string buyerIdNo = null;
			if (this._dtInvoiceInfo != null)
			{
				invoiceType = this._dtInvoiceInfo.Rows[0]["invoiceType"].ToString();
				templateCode = this._dtInvoiceInfo.Rows[0]["templateCode"].ToString();
				invoiceSeries = this._dtInvoiceInfo.Rows[0]["invoiceSeries"].ToString();
				string text = this._dtInvoiceInfo.Rows[0]["invoiceIssuedDate"].ToString();
				currencyCode = this._dtInvoiceInfo.Rows[0]["currencyCode"].ToString();
				adjustmentType = this._dtInvoiceInfo.Rows[0]["adjustmentType"].ToString();
				invoiceNote = this._dtInvoiceInfo.Rows[0]["invoiceNote"].ToString();
				originalInvoiceId = this._dtInvoiceInfo.Rows[0]["originalInvoiceId"].ToString();
				adjustmentInvoiceType = this._dtInvoiceInfo.Rows[0]["adjustmentInvoiceType"].ToString();
				originalInvoiceIssueDate = this._dtInvoiceInfo.Rows[0]["originalInvoiceIssueDate"].ToString();
				additionalReferenceDesc = this._dtInvoiceInfo.Rows[0]["additionalReferenceDesc"].ToString();
				additionalReferenceDate = this._dtInvoiceInfo.Rows[0]["additionalReferenceDate"].ToString();
				paymentStatus = ((this._dtInvoiceInfo.Rows[0]["paymentStatus"].ToString() == "1") ? "true" : "false");
				paymentType = this._dtInvoiceInfo.Rows[0]["paymentType"].ToString();
				paymentTypeName = this._dtInvoiceInfo.Rows[0]["paymentTypeName"].ToString();
				cusGetInvoiceRight = ((this._dtInvoiceInfo.Rows[0]["cusGetInvoiceRight"].ToString() == "1") ? "true" : "false");
				buyerIdType = this._dtInvoiceInfo.Rows[0]["buyerIdType"].ToString();
				buyerIdNo = this._dtInvoiceInfo.Rows[0]["buyerIdNo"].ToString();
				string text2 = this._dtInvoiceInfo.Rows[0]["uuId"].ToString();
			}
			return new InvoiceInfo
			{
				invoiceType = invoiceType,
				templateCode = templateCode,
				invoiceSeries = invoiceSeries,
				invoiceIssuedDate = ((long)Convert.ToDateTime(DateTime.UtcNow).Subtract(new DateTime(1970, 1, 1)).TotalMilliseconds).ToString(),
				currencyCode = currencyCode,
				adjustmentType = adjustmentType,
				invoiceNote = invoiceNote,
				originalInvoiceId = originalInvoiceId,
				adjustmentInvoiceType = adjustmentInvoiceType,
				originalInvoiceIssueDate = originalInvoiceIssueDate,
				additionalReferenceDate = additionalReferenceDate,
				additionalReferenceDesc = additionalReferenceDesc,
				paymentStatus = paymentStatus,
				paymentType = paymentType,
				paymentTypeName = paymentTypeName,
				cusGetInvoiceRight = cusGetInvoiceRight,
				buyerIdType = buyerIdType,
				buyerIdNo = buyerIdNo,
				uuId = Guid.NewGuid().ToString()
			};
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000047CC File Offset: 0x000029CC
		private BuyerInfo CreateBuyerInfo()
		{
			string buyerName = null;
			string buyerLegalName = null;
			string buyerTaxCode = null;
			string buyerAddressLine = null;
			string buyerPhoneNumber = null;
			string buyerEmail = null;
			string buyerFaxNumber = null;
			string buyerIdNo = null;
			string buyerIdType = null;
			string buyerBankName = null;
			string buyerBankAccount = null;
			string ten_nhanvien = null;
			if (this._dtBuyerInfo != null)
			{
				buyerName = this._dtBuyerInfo.Rows[0]["buyerName"].ToString();
				buyerLegalName = this._dtBuyerInfo.Rows[0]["buyerLegalName"].ToString();
				buyerTaxCode = this._dtBuyerInfo.Rows[0]["buyerTaxCode"].ToString();
				buyerAddressLine = this._dtBuyerInfo.Rows[0]["buyerAddressLine"].ToString();
				buyerPhoneNumber = this._dtBuyerInfo.Rows[0]["buyerPhoneNumber"].ToString();
				buyerEmail = this._dtBuyerInfo.Rows[0]["buyerEmail"].ToString();
				buyerFaxNumber = this._dtBuyerInfo.Rows[0]["buyerFaxNumber"].ToString();
				buyerBankName = this._dtBuyerInfo.Rows[0]["buyerBankName"].ToString();
				buyerBankAccount = this._dtBuyerInfo.Rows[0]["buyerBankAccount"].ToString();
				buyerIdNo = this._dtInvoiceInfo.Rows[0]["buyerIdNo"].ToString();
				buyerIdType = this._dtInvoiceInfo.Rows[0]["buyerIdType"].ToString();
				ten_nhanvien = this._dtBuyerInfo.Rows[0]["ten_nhanvien"].ToString();
			}
			return new BuyerInfo
			{
				buyerName = buyerName,
				buyerLegalName = buyerLegalName,
				buyerTaxCode = buyerTaxCode,
				buyerAddressLine = buyerAddressLine,
				buyerPhoneNumber = buyerPhoneNumber,
				buyerEmail = buyerEmail,
				buyerFaxNumber = buyerFaxNumber,
				buyerBankName = buyerBankName,
				buyerBankAccount = buyerBankAccount,
				buyerIdNo = buyerIdNo,
				buyerIdType = buyerIdType,
				ten_nhanvien = ten_nhanvien
			};
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00004A28 File Offset: 0x00002C28
		private SellerInfo CreateSellerInfo()
		{
			string sellerLegalName = null;
			string sellerTaxCode = null;
			string sellerAddressLine = null;
			string sellerPhoneNumber = null;
			string sellerEmail = null;
			string sellerBankName = null;
			string sellerBankAccount = null;
			return new SellerInfo
			{
				sellerLegalName = sellerLegalName,
				sellerTaxCode = sellerTaxCode,
				sellerAddressLine = sellerAddressLine,
				sellerPhoneNumber = sellerPhoneNumber,
				sellerEmail = sellerEmail,
				sellerBankName = sellerBankName,
				sellerBankAccount = sellerBankAccount
			};
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00004A98 File Offset: 0x00002C98
		private List<ItemInfo> CreateItemInfo()
		{
			List<ItemInfo> list = new List<ItemInfo>();
			foreach (DataRow dataRow in this._dtItemInfo.AsEnumerable())
			{
				list.Add(new ItemInfo
				{
					lineNumber = dataRow["lineNumber"].ToString(),
					itemCode = dataRow["itemCode"].ToString(),
					itemName = dataRow["itemName"].ToString(),
					unitName = dataRow["unitName"].ToString(),
					unitPrice = dataRow["unitPrice"].ToString(),
					quantity = dataRow["quantity"].ToString(),
					itemTotalAmountWithoutTax = dataRow["itemTotalAmountWithoutTax"].ToString(),
					taxPercentage = dataRow["taxPercentage"].ToString(),
					taxAmount = dataRow["taxAmount"].ToString(),
					discount = dataRow["discount"].ToString(),
					itemDiscount = dataRow["itemDiscount"].ToString(),
					adjustmentTaxAmount = dataRow["adjustmentTaxAmount"].ToString(),
					isIncreaseItem = dataRow["isIncreaseItem"].ToString()
				});
			}
			return list;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00004C50 File Offset: 0x00002E50
		private SummarizeInfo CreateSummarizeInfo()
		{
			string sumOfTotalLineAmountWithoutTax = null;
			string totalAmountWithoutTax = null;
			string totalTaxAmount = null;
			string totalAmountWithTax = null;
			string totalAmountWithTaxInWords = null;
			string discountAmount = null;
			string settlementDiscountAmount = null;
			string taxPercentage = null;
			if (this._dtSummarizeInfo != null)
			{
				sumOfTotalLineAmountWithoutTax = this._dtSummarizeInfo.Rows[0]["sumOfTotalLineAmountWithoutTax"].ToString();
				totalAmountWithoutTax = this._dtSummarizeInfo.Rows[0]["totalAmountWithoutTax"].ToString();
				totalTaxAmount = this._dtSummarizeInfo.Rows[0]["totalTaxAmount"].ToString();
				totalAmountWithTax = this._dtSummarizeInfo.Rows[0]["totalAmountWithTax"].ToString();
				totalAmountWithTaxInWords = Utility.DocSoThanhChu(this._dtSummarizeInfo.Rows[0]["totalAmountWithTaxInWords"].ToString());
				discountAmount = this._dtSummarizeInfo.Rows[0]["discountAmount"].ToString();
				settlementDiscountAmount = this._dtSummarizeInfo.Rows[0]["settlementDiscountAmount"].ToString();
				taxPercentage = this._dtSummarizeInfo.Rows[0]["taxPercentage"].ToString();
			}
			return new SummarizeInfo
			{
				sumOfTotalLineAmountWithoutTax = sumOfTotalLineAmountWithoutTax,
				totalAmountWithoutTax = totalAmountWithoutTax,
				totalTaxAmount = totalTaxAmount,
				totalAmountWithTax = totalAmountWithTax,
				totalAmountWithTaxInWords = totalAmountWithTaxInWords,
				discountAmount = discountAmount,
				settlementDiscountAmount = settlementDiscountAmount,
				taxPercentage = taxPercentage
			};
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00004DF4 File Offset: 0x00002FF4
		public bool SendInvoice(string sohoadon, int ingop)
		{
			bool result;
			try
			{
				bool flag;
				if (ingop == 0)
				{
					DataSet dataSet = SPs.HoahonLaythongtinGuilencong(sohoadon, new int?(ingop)).GetDataSet();
					this._dtBuyerInfo = dataSet.Tables[0];
					this._dtItemInfo = dataSet.Tables[1];
					this._dtSummarizeInfo = dataSet.Tables[2];
					this._dtInvoiceInfo = dataSet.Tables[3];
					InvoiceInfo objInvoiceInfo = this.CreateInvoiceInfo();
					BuyerInfo objBuyer = this.CreateBuyerInfo();
					SellerInfo objSeller = this.CreateSellerInfo();
					List<ItemInfo> lstItem = this.CreateItemInfo();
					SummarizeInfo objSummary = this.CreateSummarizeInfo();
					flag = new InvoiceTranfer().CreateInvoiceTranfer(objInvoiceInfo, objBuyer, objSeller, lstItem, objSummary);
				}
				else
				{
					DataSet dataSet = SPs.HoahonLaythongtinGuilencong(sohoadon, new int?(ingop)).GetDataSet();
					this._dtBuyerInfo = dataSet.Tables[0];
					this._dtItemInfo = dataSet.Tables[1];
					this._dtSummarizeInfo = dataSet.Tables[2];
					this._dtInvoiceInfo = dataSet.Tables[3];
					InvoiceInfo objInvoiceInfo = this.CreateInvoiceInfo();
					BuyerInfo objBuyer = this.CreateBuyerInfo();
					SellerInfo objSeller = this.CreateSellerInfo();
					List<ItemInfo> lstItem = this.CreateItemInfo();
					SummarizeInfo objSummary = this.CreateSummarizeInfo();
					flag = new InvoiceTranfer().CreateInvoiceTranfer(objInvoiceInfo, objBuyer, objSeller, lstItem, objSummary);
				}
				result = flag;
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0400000E RID: 14
		private DataTable _dtBuyerInfo = new DataTable();

		// Token: 0x0400000F RID: 15
		private DataTable _dtInvoiceInfo = new DataTable();

		// Token: 0x04000010 RID: 16
		private DataTable _dtItemInfo = new DataTable();

		// Token: 0x04000011 RID: 17
		private DataTable _dtSellerInfo = new DataTable();

		// Token: 0x04000012 RID: 18
		private DataTable _dtSummarizeInfo = new DataTable();
	}
}
