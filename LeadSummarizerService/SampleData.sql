-- Sample Data for Testing Lead Summarization Service
-- This script inserts test data for demonstration purposes

-- Insert sample clients
INSERT INTO Clients (ClientName, Email, Phone, Company, CurrentStatus, CreatedDate, EstimatedValue, Industry) VALUES
('John Smith', 'john.smith@example.com', '555-0101', 'Tech Solutions Inc', 'Active', DATEADD(MONTH, -4, GETUTCDATE()), 75000, 'Technology'),
('Sarah Johnson', 'sarah.j@example.com', '555-0102', 'Global Enterprises', 'In Progress', DATEADD(MONTH, -3, GETUTCDATE()), 150000, 'Consulting'),
('Michael Chen', 'mchen@example.com', '555-0103', 'Innovation Labs', 'Proposal Sent', DATEADD(MONTH, -2, GETUTCDATE()), 100000, 'Software'),
('Emily Davis', 'emily.davis@example.com', '555-0104', 'Market Leaders Corp', 'Cold', DATEADD(MONTH, -5, GETUTCDATE()), 50000, 'Manufacturing'),
('Robert Wilson', 'rwilson@example.com', '555-0105', 'Future Ventures', 'Negotiation', DATEADD(MONTH, -1, GETUTCDATE()), 200000, 'Fintech');

-- Insert sample actions for John Smith (ClientId = 1)
INSERT INTO ClientActions (ClientId, ActionTypeId, ActionDate, Notes, Status, Value) VALUES
(1, 1, DATEADD(DAY, -120, GETUTCDATE()), 'Initial outreach email', 'Sent', NULL),
(1, 2, DATEADD(DAY, -110, GETUTCDATE()), 'First call - discussed needs', 'Completed', NULL),
(1, 5, DATEADD(DAY, -90, GETUTCDATE()), 'Product demo conducted', 'Completed', NULL),
(1, 4, DATEADD(DAY, -75, GETUTCDATE()), 'Quote provided at $75k', 'Pending', 75000),
(1, 3, DATEADD(DAY, -45, GETUTCDATE()), 'Follow-up meeting to address questions', 'Completed', NULL),
(1, 1, DATEADD(DAY, -20, GETUTCDATE()), 'Sent additional case studies', 'Sent', NULL);

-- Insert sample actions for Sarah Johnson (ClientId = 2)
INSERT INTO ClientActions (ClientId, ActionTypeId, ActionDate, Notes, Status, Value) VALUES
(2, 1, DATEADD(DAY, -95, GETUTCDATE()), 'Sent introduction', 'Sent', NULL),
(2, 2, DATEADD(DAY, -85, GETUTCDATE()), 'Discovery call - detailed requirements', 'Completed', NULL),
(2, 6, DATEADD(DAY, -60, GETUTCDATE()), 'Proposal presented in meeting', 'Presented', 150000),
(2, 3, DATEADD(DAY, -40, GETUTCDATE()), 'Negotiation meeting', 'Completed', NULL),
(2, 1, DATEADD(DAY, -15, GETUTCDATE()), 'Sent revised proposal', 'Sent', NULL);

-- Insert sample actions for Michael Chen (ClientId = 3)
INSERT INTO ClientActions (ClientId, ActionTypeId, ActionDate, Notes, Status, Value) VALUES
(3, 1, DATEADD(DAY, -80, GETUTCDATE()), 'Cold email outreach', 'Sent', NULL),
(3, 2, DATEADD(DAY, -70, GETUTCDATE()), 'Quick call - interested', 'Completed', NULL),
(3, 5, DATEADD(DAY, -50, GETUTCDATE()), 'Full product walkthrough', 'Completed', NULL),
(3, 6, DATEADD(DAY, -30, GETUTCDATE()), 'Formal proposal sent', 'Sent', 100000),
(3, 1, DATEADD(DAY, -10, GETUTCDATE()), 'Sent technical specifications', 'Sent', NULL);

-- Insert sample actions for Emily Davis (ClientId = 4)
INSERT INTO ClientActions (ClientId, ActionTypeId, ActionDate, Notes, Status, Value) VALUES
(4, 1, DATEADD(DAY, -150, GETUTCDATE()), 'Initial email - no response', 'Sent', NULL),
(4, 2, DATEADD(DAY, -120, GETUTCDATE()), 'Left voicemail', 'Left message', NULL),
(4, 1, DATEADD(DAY, -90, GETUTCDATE()), 'Follow-up email', 'Sent', NULL);

-- Insert sample actions for Robert Wilson (ClientId = 5)
INSERT INTO ClientActions (ClientId, ActionTypeId, ActionDate, Notes, Status, Value) VALUES
(5, 1, DATEADD(DAY, -120, GETUTCDATE()), 'Inbound inquiry', 'Received', NULL),
(5, 2, DATEADD(DAY, -110, GETUTCDATE()), 'Initial consultation', 'Completed', NULL),
(5, 5, DATEADD(DAY, -85, GETUTCDATE()), 'Full platform demo', 'Completed', NULL),
(5, 6, DATEADD(DAY, -60, GETUTCDATE()), 'Proposal submitted', 'Submitted', 200000),
(5, 3, DATEADD(DAY, -30, GETUTCDATE()), 'Price negotiation', 'Completed', NULL),
(5, 1, DATEADD(DAY, -5, GETUTCDATE()), 'Sent contract for review', 'Sent', 200000);

-- Update LastUpdated for all clients
UPDATE Clients SET LastUpdated = GETUTCDATE();

PRINT 'Sample data inserted successfully!';
PRINT '5 test clients created with realistic action histories';
PRINT 'Ready for testing the Lead Summarization Service';
