# VMS HIS (Hospital Information System)

## Overview
VMS HIS is a comprehensive Hospital Information System designed to manage various aspects of hospital operations, including patient management, medical records, billing, and reporting. The application is built using the Microsoft .NET Framework and employs a Windows Forms interface.

## Technology Stack
- **Language**: C#
- **Framework**: .NET Framework
- **UI Library**: Janus Windows Forms Controls
- **Reporting**: Crystal Reports, Aspose.Words, GemBox.Spreadsheet
- **Database**: SQL Server (accessed via `VNS.Dal`, `SubSonic`, and `Interop.SQLDMO`)
- **Imaging**: Leadtools

## Key Features
- **Patient Management**: Registration, admission, discharge, and transfer.
- **Electronic Medical Records (EMR)**: Managing patient history and examination details.
- **Billing & Insurance**: Handling payments and health insurance (BHYT) claims.
- **Laboratory & Pharmacy**: Integration with LIS (Laboratory Information System) and Pharmacy modules.
- **Reporting**: Extensive reporting capabilities using Crystal Reports and Excel exports.

## Setup & Installation
1. **Prerequisites**:
   - Visual Studio (2010 or later recommended for this legacy stack).
   - SQL Server.
   - Required third-party libraries (Janus, Crystal Reports, Leadtools) must be installed or referenced correctly from the project folders.

2. **Configuration**:
   - Check `App.config` or connection string files to configure the database connection.

## Troubleshooting

### "Chưa tồn tại file HISLinkMessage.XML..." Error
If you encounter the error message:
> "Chưa tồn tại file HISLinkMessage.XML để hiển thị các thông báo trong hệ thống. Đề nghị liên hệ với Admin để có file này!"

**Solution**:
1. Create a file named `HISLinkMessage.XML` in the application's startup directory (where the `.exe` file is located).
2. Ensure the file contains valid XML defining the system messages. A sample structure is:
   ```xml
   <?xml version="1.0" encoding="utf-8"?>
   <Messages>
     <Message>
       <Msg_Code>DEFAULT</Msg_Code>
       <VnMsg_Content>Thông báo mặc định</VnMsg_Content>
       <Msg_Type>INFOR</Msg_Type>
     </Message>
   </Messages>
   ```
