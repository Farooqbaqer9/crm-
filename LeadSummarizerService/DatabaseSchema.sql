-- Lead Management Database Schema
-- Run this script to create the necessary tables for the Lead Summarization Service

-- Create ActionTypes table
CREATE TABLE ActionTypes (
    ActionTypeId INT PRIMARY KEY IDENTITY(1,1),
    ActionName NVARCHAR(255) NOT NULL,
    Description NVARCHAR(MAX),
    Category INT
);

-- Create Clients table
CREATE TABLE Clients (
    ClientId INT PRIMARY KEY IDENTITY(1,1),
    ClientName NVARCHAR(255) NOT NULL,
    Email NVARCHAR(255),
    Phone NVARCHAR(20),
    Company NVARCHAR(255),
    CurrentStatus NVARCHAR(50),
    CreatedDate DATETIME DEFAULT GETUTCDATE(),
    LastUpdated DATETIME DEFAULT GETUTCDATE(),
    EstimatedValue INT,
    Industry NVARCHAR(100)
);

-- Create ClientActions table
CREATE TABLE ClientActions (
    ActionId INT PRIMARY KEY IDENTITY(1,1),
    ClientId INT NOT NULL,
    ActionTypeId INT NOT NULL,
    ActionDate DATETIME NOT NULL DEFAULT GETUTCDATE(),
    Notes NVARCHAR(MAX),
    Status NVARCHAR(100),
    Value DECIMAL(10,2),
    FOREIGN KEY (ClientId) REFERENCES Clients(ClientId),
    FOREIGN KEY (ActionTypeId) REFERENCES ActionTypes(ActionTypeId)
);

-- Create indexes for performance
CREATE INDEX IX_ClientActions_ClientId ON ClientActions(ClientId);
CREATE INDEX IX_ClientActions_ActionDate ON ClientActions(ActionDate);
CREATE INDEX IX_Clients_CreatedDate ON Clients(CreatedDate);
CREATE INDEX IX_Clients_LastUpdated ON Clients(LastUpdated);

-- Insert sample action types
INSERT INTO ActionTypes (ActionName, Description, Category) VALUES
('Email Sent', 'Sent an email to the client', 1),
('Call', 'Made a phone call', 2),
('Meeting', 'Scheduled or completed meeting', 3),
('Quote Provided', 'Sent pricing quote', 4),
('Demo', 'Product demonstration', 3),
('Proposal', 'Sent formal proposal', 4),
('Contract Sent', 'Sent contract for signature', 5),
('Payment Received', 'Payment received from client', 6),
('Follow-up', 'Follow-up communication', 1);

PRINT 'Database schema created successfully!';
PRINT 'Tables created: ActionTypes, Clients, ClientActions';
PRINT 'Sample action types inserted';
