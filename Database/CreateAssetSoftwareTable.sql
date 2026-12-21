CREATE TABLE dbo.AssetSoftware(
    assetID INT NOT NULL,
    softwareID INT NOT NULL,
    linkDate DATE NOT NULL,
CONSTRAINT PK_AssetSoftware
    PRIMARY KEY (assetID, softwareID),
CONSTRAINT FK_AssetSoftware_Asset
    FOREIGN KEY (assetID)
    REFERENCES dbo.Asset(assetID),
CONSTRAINT FK_AssetSoftware_Software
    FOREIGN KEY (softwareID)
    REFERENCES dbo.Software(softwareID)
);