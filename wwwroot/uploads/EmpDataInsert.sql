USE [HRIS_TIA]
GO

INSERT INTO [dbo].[EmpData]
           ([CompanyId]
           ,[EmpId]
           ,[EmpName]
           ,[EmpNameEn]
           ,[Idnumber]
           ,[Birthday]
           ,[DeptId]
           ,[PostId]
           ,[PassportName]
           ,[TaxId]
           ,[EmpTypeId]
           ,[SalaryReportDeptId]
           ,[HireId]
           ,[CostId]
           ,[Health]
           ,[NationId]
           ,[F183]
           ,[Match]
           ,[WorkLocationId]
           ,[Sex]
           ,[JobTitleId]
           ,[Married]
           ,[OutJobTitleId]
           ,[BringNumber]
           ,[PositionId]
           ,[Blood]
           ,[GradeId]
           ,[OfficialRank]
           ,[EmergencyName]
           ,[EmergencyPhone]
           ,[JobFunctionId]
           ,[MilitaryId]
           ,[Mobile]
           ,[Tel]
           ,[IntroducerId]
           ,[Introducer]
           ,[RegisterTel]
           ,[Address]
           ,[RegisterAddress]
           ,[PersonalEmail]
           ,[CompanyEmail]
           ,[ExtensionNumber]
           ,[AssumeDate]
           ,[LeaveDate]
           ,[HistoryDate]
           ,[TrailDate]
           ,[EndSalary]
           ,[NeverHireFlag]
           ,[EmpPicPath]
           ,[EmergencyAddress]
           ,[EmergencyRelation]
           ,[Remark]
           ,[NationType]
           ,[SalaryRoleId]
           ,[MoeaEmpType]
           ,[MoeaHireType]
           ,[SpecialIdentity]
           ,[ForeignType]
           ,[IsShift]
           ,[GovEmp]
           ,[GovInsureDate]
           ,[EmpFirstName]
           ,[EmpLastName]
           ,[EmpFirstNameEn]
           ,[EmpLastNameEn]
           ,[PresentDate]
           ,[RetireDate]
           ,[GovEmpRetireDate]
           ,[DisabilityId]
           ,[DisabilityLevel]
           ,[AboriginesCode]
           ,[AboriginesId]
           ,[PrintSort]
           ,[GovEmpYear]
           ,[GovRetireYear]
           ,[AdAccount]
           ,[UpdateDate]
           ,[UpdateUserId]
           ,[CreateDate]
           ,[CreateUserId])
     VALUES
           (<CompanyId, int,>
           ,<EmpId, nvarchar(50),>
           ,<EmpName, nvarchar(100),>
           ,<EmpNameEn, nvarchar(100),>
           ,<Idnumber, nvarchar(50),>
           ,<Birthday, datetime,>
           ,<DeptId, int,>
           ,<PostId, nvarchar(50),>
           ,<PassportName, nvarchar(100),>
           ,<TaxId, nvarchar(50),>
           ,<EmpTypeId, int,>
           ,<SalaryReportDeptId, int,>
           ,<HireId, int,>
           ,<CostId, int,>
           ,<Health, nvarchar(1),>
           ,<NationId, int,>
           ,<F183, bit,>
           ,<Match, bit,>
           ,<WorkLocationId, int,>
           ,<Sex, nvarchar(1),>
           ,<JobTitleId, int,>
           ,<Married, bit,>
           ,<OutJobTitleId, int,>
           ,<BringNumber, int,>
           ,<PositionId, int,>
           ,<Blood, nvarchar(50),>
           ,<GradeId, int,>
           ,<OfficialRank, int,>
           ,<EmergencyName, nvarchar(100),>
           ,<EmergencyPhone, nvarchar(100),>
           ,<JobFunctionId, int,>
           ,<MilitaryId, int,>
           ,<Mobile, nvarchar(50),>
           ,<Tel, nvarchar(50),>
           ,<IntroducerId, int,>
           ,<Introducer, nvarchar(50),>
           ,<RegisterTel, nvarchar(50),>
           ,<Address, nvarchar(500),>
           ,<RegisterAddress, nvarchar(500),>
           ,<PersonalEmail, nvarchar(100),>
           ,<CompanyEmail, nvarchar(100),>
           ,<ExtensionNumber, nvarchar(100),>
           ,<AssumeDate, datetime2(7),>
           ,<LeaveDate, datetime2(7),>
           ,<HistoryDate, datetime2(7),>
           ,<TrailDate, datetime2(7),>
           ,<EndSalary, bit,>
           ,<NeverHireFlag, bit,>
           ,<EmpPicPath, nvarchar(max),>
           ,<EmergencyAddress, nvarchar(150),>
           ,<EmergencyRelation, nvarchar(50),>
           ,<Remark, nvarchar(100),>
           ,<NationType, bit,>
           ,<SalaryRoleId, int,>
           ,<MoeaEmpType, nvarchar(2),>
           ,<MoeaHireType, nvarchar(1),>
           ,<SpecialIdentity, nvarchar(50),>
           ,<ForeignType, nvarchar(1),>
           ,<IsShift, bit,>
           ,<GovEmp, bit,>
           ,<GovInsureDate, datetime2(7),>
           ,<EmpFirstName, nvarchar(50),>
           ,<EmpLastName, nvarchar(50),>
           ,<EmpFirstNameEn, nvarchar(100),>
           ,<EmpLastNameEn, nvarchar(100),>
           ,<PresentDate, datetime2(7),>
           ,<RetireDate, datetime2(7),>
           ,<GovEmpRetireDate, datetime2(7),>
           ,<DisabilityId, int,>
           ,<DisabilityLevel, int,>
           ,<AboriginesCode, int,>
           ,<AboriginesId, int,>
           ,<PrintSort, int,>
           ,<GovEmpYear, decimal(3,1),>
           ,<GovRetireYear, decimal(3,1),>
           ,<AdAccount, nvarchar(50),>
           ,<UpdateDate, datetime2(7),>
           ,<UpdateUserId, int,>
           ,<CreateDate, datetime2(7),>
           ,<CreateUserId, int,>)
GO


