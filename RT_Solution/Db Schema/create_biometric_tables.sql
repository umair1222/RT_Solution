-- Create EmployeeFingerprints table to store fingerprint minutiae templates
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[EmployeeFingerprints]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[EmployeeFingerprints] (
        [FingerprintId] INT IDENTITY(1,1) PRIMARY KEY,
        [EmployeeId] INT NOT NULL,
        [FingerIndex] INT NOT NULL DEFAULT 0, -- 0: Right Index, 1: Right Thumb, etc.
        [TemplateData] VARCHAR(MAX) NOT NULL, -- Base64 encoded DP template
        [CreatedAt] DATETIME NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT [FK_EmployeeFingerprints_Employees] FOREIGN KEY ([EmployeeId]) 
            REFERENCES [dbo].[Employees] ([EmployeeId]) ON DELETE CASCADE
    );

    CREATE NONCLUSTERED INDEX [IX_EmployeeFingerprints_EmployeeId] 
        ON [dbo].[EmployeeFingerprints]([EmployeeId]);
        
    PRINT 'EmployeeFingerprints table created successfully.';
END
ELSE
BEGIN
    PRINT 'EmployeeFingerprints table already exists.';
END
