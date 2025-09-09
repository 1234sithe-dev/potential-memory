INSERT INTO Invoices
(Number, Status, IssueDate, DueDate, Service, UnitPrice, Quantity, ClientName, Email, Phone, Address)
VALUES
    ('100001', 'Paid',    '2024-12-25', '2024-12-31', 'Proofreading', 10.00, 30, 'John Doe',        'john@gmail.com',   '9876543210', 'New York'),
    ('100002', 'Pending', '2024-12-26', NULL,         'Proofreading', 12.00, 50, 'Garrett Winters', 'garrett@gmail.com','99888888',   'Chicago'),
    ('100003', 'Paid',    '2024-12-26', '2025-01-15', 'Translation',  15.00, 20, 'Ashton Cox',      'ashton@gmail.com', '99887766',   'Los Angeles'),
    ('100004', 'Pending', '2024-12-27', '2025-01-20', 'Editing',      20.00, 10, 'Cedric Kelly',    'cedric@gmail.com', '99881122',   'Houston'),
    ('100005', 'Paid',    '2024-12-28', '2025-01-25', 'Proofreading', 12.50, 12, 'Airi Satou',      'airi@gmail.com',   '99889977',   'Boston'),
    ('100006', 'Pending', '2025-01-01', NULL,         'Translation',  18.00, 14, 'Brielle Williamson','brielle@gmail.com','99882233',  'Seattle'),
    ('100007', 'Paid',    '2025-01-02', '2025-01-30', 'Proofreading', 10.00, 25, 'Herrod Chandler', 'herrod@gmail.com', '99883344',   'Miami'),
    ('100008', 'Pending', '2025-01-05', NULL,         'Editing',      22.00, 18, 'Rhona Davidson',  'rhona@gmail.com',  '99884455',   'San Francisco'),
    ('100009', 'Paid',    '2025-01-06', '2025-02-01', 'Translation',  16.00, 22, 'Colleen Hurst',   'colleen@gmail.com','99885566',   'Denver'),
    ('100010', 'Pending', '2025-01-07', '2025-02-10', 'Proofreading', 12.00, 30, 'Sonya Frost',     'sonya@gmail.com',  '99886677',   'Dallas');

