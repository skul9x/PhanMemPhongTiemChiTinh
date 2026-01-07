# Project Structure

## Root Directory (`c:\Users\Admin\Desktop\Crackkk`)

### Core Components
- **`VNS.HIS.UI`**: Contains the main User Interface forms and controls for the HIS application.
- **`VNS.Dal` / `VNS.Dal.2`**: Data Access Layer. Likely contains the database context, repositories, and generated code for database interaction (possibly using SubSonic).
- **`VNS.Libs` / `VNS.Libs.2`**: Common utility libraries, helper classes, and shared logic used across the application.
- **`VNS.Bus`**: Business Logic Layer (Business Service).
- **`VNS.UCs`**: User Controls (reusable UI components).

### Modules
- **`VMS.HIS.BA`**: Benh An (Medical Records) module.
- **`VMS.HIS.BHYT`**: Bao Hiem Y Te (Health Insurance) module.
- **`VMS.HIS.KN`**: Kiem Nghiem (Testing/Inspection) module.
- **`VMS.HIS.KSK`**: Kham Suc Khoe (Health Checkup) module.
- **`VMS.Viettel.Pharmacy`**: Pharmacy integration (possibly with Viettel services).
- **`VMS.LIS.CommonLibrary`**: Laboratory Information System common library.

### Third-Party Libraries & Dependencies
- **`Janus.*`**: UI controls for grids, ribbons, schedules, etc.
- **`CrystalDecisions.*`**: Crystal Reports for generating reports.
- **`Leadtools.*`**: Imaging SDK for handling medical images (DICOM, etc.).
- **`Aspose.Words`**: Word document processing.
- **`GemBox.Spreadsheet`**: Excel spreadsheet processing.
- **`Castle.*`**: Castle Windsor (Inversion of Control container).
- **`NLog` / `log4net`**: Logging frameworks.

### Other Directories
- **`AdminWS`**: Likely a Web Service for administrative tasks.
- **`ConfigProperty`**: Configuration management.
- **`SysMessage`**: System message handling.
- **`UpdateVer`**: Auto-update mechanism.
- **`reports`**: Contains report templates (RPT files).

## Key Files
- **`HISLinkMessage.XML`**: (Required) Configuration file for system messages. Missing this file causes startup errors.
