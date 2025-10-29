USE Test9

INSERT INTO [dbo].[User] ([Address], PhoneNumber, Email)
VALUES
    ('123 Main St', '555-1234', 'user1@dashcmp.com'),
    ('456 Elm St', '555-5678', 'user2@dashcmp.com'),
    ('789 Oak St', '555-9012', 'user3@dashcmp.com'),
    ('321 Pine St', '555-3456', 'user4@dashcmp.com'),
    ('654 Maple St', '555-7890', 'user5@dashcmp.com'),
    ('987 Cedar St', '555-2345', 'user6@dashcmp.com'),
    ('159 Birch St', '555-6789', 'user7@dashcmp.com'),
    ('753 Walnut St', '555-0123', 'user8@dashcmp.com'),
    ('246 Spruce St', '555-4567', 'user9@dashcmp.com'),
    ('369 Cherry St', '555-8901', 'user10@dashcmp.com'),
    ('582 Ash St', '555-1235', 'user11@dashcmp.com'),
    ('795 Sycamore St', '555-5679', 'user12@dashcmp.com'),
    ('468 Pineapple St', '555-9013', 'user13@dashcmp.com'),
    ('531 Orange St', '555-3457', 'user14@dashcmp.com'),
    ('874 Grape St', '555-7891', 'user15@dashcmp.com'),
    ('243 Lemon St', '555-2346', 'user16@dashcmp.com'),
    ('967 Lime St', '555-6780', 'user17@dashcmp.com'),
    ('358 Banana St', '555-0124', 'user18@dashcmp.com'),
    ('741 Mango St', '555-4568', 'user19@dashcmp.com'),
    ('825 Papaya St', '555-8902', 'user20@dashcmp.com'),
	('825 Egy St', '555-6666', 'user21@dashcmp.com'),
	('829 Giza St', '555-2222', 'user22@dashcmp.com');



INSERT INTO [dbo].[User] ([Address], PhoneNumber, Email)
VALUES
    ('123 Sphinx Street, Giza', '555-1001', 'egtexco@example.com'),
    ('456 Nile Avenue, Alexandria', '555-1002', 'nilett@example.com'),
    ('789 Pyramid Road, Cairo', '555-1003', 'sphinxelec@example.com'),
    ('101 Cleopatra Boulevard, Shubra El Kheima', '555-1004', 'cleoconst@example.com'),
    ('202 Pharaoh Plaza, Port Said', '555-1005', 'pharpharma@example.com'),
    ('303 Pyramid Parkway, Suez', '555-1006', 'pyrpetro@example.com'),
    ('404 Nefertiti Avenue, Luxor', '555-1007', 'nefertiti@example.com'),
    ('505 Lotus Lane, Mansoura', '555-1008', 'lotuslog@example.com'),
    ('606 Delta Drive, El-Mahalla El-Kubra', '555-1009', 'deltadairy@example.com'),
    ('707 Sakkara Street, Tanta', '555-1010', 'sakkara@example.com'),
    ('808 Luxor Loop, Asyut', '555-1011', 'luxorleather@example.com'),
    ('909 Nasser Street, Ismailia', '555-1012', 'nassereng@example.com'),
    ('1010 Giza Gardens, Fayyum', '555-1013', 'gizaglass@example.com'),
    ('1111 Alexandria Avenue, Zagazig', '555-1014', 'alexagri@example.com'),
    ('1212 Nubian Road, Aswan', '555-1015', 'nubianconst@example.com'),
    ('1313 Cairo Court, Cairo', '555-1016', 'cairoconsult@example.com'),
    ('1414 Nile Boulevard, Alexandria', '555-1017', 'nilenavco@example.com'),
    ('1515 Memphis Lane, Giza', '555-1018', 'memphismotors@example.com'),
    ('1616 Upper Egypt Street, Shubra El Kheima', '555-1019', 'upperelec@example.com'),
    ('1717 Rosetta Road, Port Said', '555-1020', 'rosettarealestate@example.com');


INSERT INTO Employee (ExperienceYears, EmploymentDate, Salary, National_Id, Fname, Lname, password, CompanyId, eEmail)
VALUES
	(10, '2015-04-05', 100000, '82111190123456', 'Ahmed', 'Fathi', 'password21', 'Mg001','user21@dashcmp.com')

INSERT INTO Employee (ExperienceYears, EmploymentDate, Salary, National_Id, Fname, Lname, password, CompanyId, eEmail)
VALUES
    (2, '2022-03-15', 50000, '30403012650421', 'Ahmed', 'Mohamed', 'password1', 'Lw001','user1@dashcmp.com'),
    (3, '2021-07-20', 60000, '30109123901234', 'Fatma', 'Ali', 'password2', 'Lw002','user2@dashcmp.com'),
    (5, '2020-12-10', 70000, '28605234567890', 'Amr', 'Hassan', 'password3', 'Lw003','user3@dashcmp.com'),
    (1, '2023-01-05', 45000, '26712045678901', 'Nada', 'Khalid', 'password4', 'Lw004','user4@dashcmp.com'),
    (4, '2020-05-25', 80000, '21805256789012', 'Omar', 'Abdelrahman', 'password5', 'Lw005','user5@dashcmp.com'),
    (2, '2022-09-15', 55000, '30505067890123', 'Dina', 'Youssef', 'password6', 'Lw006','user6@dashcmp.com'),
    (3, '2021-11-20', 65000, '29410278901234', 'Hassan', 'Sayed', 'password7', 'Lw007','user7@dashcmp.com'),
    (6, '2020-04-10', 75000, '30911189012345', 'Sara', 'Mahmoud', 'password8', 'Lw008','user8@dashcmp.com'),
    (1, '2023-02-05', 47000, '28004090123456', 'Ahmed', 'Salem', 'password9', 'Lw009','user9@dashcmp.com'),
    (4, '2020-06-25', 82000, '25112101234567', 'Layla', 'Hamdy', 'password10', 'Lw010','user10@dashcmp.com'),
    (2, '2022-08-15', 56000, '30609012345678', 'Karim', 'Samir', 'password11', 'Lw011','user11@dashcmp.com'),
    (3, '2021-10-20', 66000, '29310023456789', 'Mona', 'Hosni', 'password12', 'Lw012','user12@dashcmp.com'),
    (5, '2020-11-10', 76000, '28506134567890', 'Tamer', 'Hassanein', 'password13', 'Lw013','user13@dashcmp.com'),
    (1, '2023-03-05', 48000, '26812145678901', 'Dalia', 'Fawzy', 'password14', 'Lw014','user14@dashcmp.com'),
    (4, '2020-07-25', 83000, '21605156789012', 'Mohamed', 'Tawfik', 'password15', 'Lw015','user15@dashcmp.com'),
    (2, '2022-07-15', 57000, '30708067890123', 'Nour', 'Kamel', 'password16', 'Lw016','user16@dashcmp.com'),
    (3, '2021-09-20', 67000, '29209078901234', 'Amal', 'Ragab', 'password17', 'Lw017','user17@dashcmp.com'),
    (6, '2020-03-10', 77000, '31010189012345', 'Youssef', 'Saad', 'password18', 'Lw018','user18@dashcmp.com'),
    (1, '2023-04-05', 49000, '28111190123456', 'Rania', 'Fathi', 'password19', 'Lw019','user19@dashcmp.com'),
    (4, '2020-08-25', 84000, '25404101234567', 'Hoda', 'Mansour', 'password20', 'Lw020','user20@dashcmp.com'),
	(6, '2020-01-25', 84000, '25408901231234', 'Ahmed', 'Mansour', 'password22', 'AC001','user22@dashcmp.com');


select distinct s.Service_ID, c.[cEmail] from SubTask as ST join WORKS_ON as w on ST.subTask_Id = w.wTask_Id  join Service as s on s.Service_ID = st.tServiceId join Client_Company as c on c.cEmail = s.sClientEmail where ST.subTaskName ='" + subTaskName + "' and W.wCompanyId ='" + lawId + "'"
    
INSERT INTO [dbo].[Client_Company] (cName, cEmail, Commercial_Office_Name, Commercial_Record_History, Foreign_Contribution_percent, Company_Status, Directors_Board_Status, [Type])
VALUES
    ('Egyptian Textiles Co.', 'egtexco@example.com', 'Cairo', 1981, 0.25, 'valid', 'valid', 'contribution'),
    ('Nile Tours & Travel', 'nilett@example.com', 'Alexandria', 2017, 0.15, 'valid', 'not valid', 'Liability'),
    ('Sphinx Electronics', 'sphinxelec@example.com', 'Giza', 1981, 0.10, 'not valid', 'valid', 'One person'),
    ('Cleopatra Construction', 'cleoconst@example.com', 'Shubra El Kheima', 2017, 0.35, 'valid', 'valid', 'limited partnership'),
    ('Pharaoh Pharmaceuticals', 'pharpharma@example.com', 'Port Said', 1981, 0.20, 'valid', 'not valid', 'General Partnership'),
    ('Pyramids Petroleum', 'pyrpetro@example.com', 'Suez', 2017, 0.30, 'not valid', 'valid', 'contribution'),
    ('Nefertiti Cosmetics', 'nefertiti@example.com', 'Luxor', 1981, 0.25, 'valid', 'not valid', 'Liability'),
    ('Lotus Logistics', 'lotuslog@example.com', 'Mansoura', 2017, 0.40, 'valid', 'valid', 'One person'),
    ('Delta Dairy Co.', 'deltadairy@example.com', 'El-Mahalla El-Kubra', 1981, 0.05, 'not valid', 'valid', 'limited partnership'),
    ('Sakkara Software Solutions', 'sakkara@example.com', 'Tanta', 2017, 0.45, 'valid', 'not valid', 'General Partnership'),
    ('Luxor Leather Goods', 'luxorleather@example.com', 'Asyut', 1981, 0.30, 'valid', 'valid', 'contribution'),
    ('Nasser Naval Engineering', 'nassereng@example.com', 'Ismailia', 2017, 0.20, 'not valid', 'not valid', 'Liability'),
    ('Giza Glass Manufacturing', 'gizaglass@example.com', 'Fayyum', 1981, 0.10, 'valid', 'valid', 'One person'),
    ('Alexandria Agriculture', 'alexagri@example.com', 'Zagazig', 2017, 0.25, 'not valid', 'not valid', 'limited partnership'),
    ('Nubian Construction', 'nubianconst@example.com', 'Aswan', 1981, 0.35, 'valid', 'valid', 'General Partnership'),
    ('Cairo Consulting', 'cairoconsult@example.com', 'Cairo', 2017, 0.40, 'not valid', 'not valid', 'contribution'),
    ('Nile Navigation Co.', 'nilenavco@example.com', 'Alexandria', 1981, 0.15, 'valid', 'valid', 'Liability'),
    ('Memphis Motors', 'memphismotors@example.com', 'Giza', 2017, 0.25, 'not valid', 'not valid', 'One person'),
    ('Upper Egypt Utilities', 'upperelec@example.com', 'Shubra El Kheima', 1981, 0.20, 'valid', 'valid', 'limited partnership'),
    ('Rosetta Real Estate', 'rosettarealestate@example.com', 'Port Said', 2017, 0.30, 'not valid', 'valid', 'General Partnership');

INSERT INTO [Accountant] values ('AC001')

INSERT INTO [dbo].[lawyer] ([Degree_Enrollment], [Legal_Concentration], [ManagerId], [lCompanyId])
VALUES
    ('Cassation', 'Business Law',NULL, 'Mg001'),
    ('Associate', 'Constitutional Law', 'Mg001', 'Lw002'),
    ('Appeal', 'Criminal Law', 'Mg001', 'Lw003'),
    ('General', 'First Amendment Law', 'Mg001', 'Lw004'),
    ('Cassation', 'Health Care Law', 'Mg001', 'Lw005'),
    ('Associate', 'Intellectual Property Law', 'Mg001', 'Lw006'),
    ('Appeal', 'Business Law', 'Mg001', 'Lw007'),
    ('General', 'Constitutional Law', 'Mg001', 'Lw008'),
    ('Cassation', 'Criminal Law', 'Mg001', 'Lw009'),
    ('Associate', 'First Amendment Law', 'Mg001', 'Lw010'),
    ('Appeal', 'Health Care Law', 'Mg001', 'Lw011'),
    ('General', 'Intellectual Property Law', 'Mg001', 'Lw012'),
    ('Cassation', 'Business Law', 'Mg001', 'Lw013'),
    ('Associate', 'Constitutional Law', 'Mg001', 'Lw014'),
    ('Appeal', 'Criminal Law', 'Mg001', 'Lw015'),
    ('General', 'First Amendment Law', 'Mg001', 'Lw016'),
    ('Cassation', 'Health Care Law', 'Mg001', 'Lw017'),
    ('Associate', 'Intellectual Property Law', 'Mg001', 'Lw018'),
    ('Appeal', 'Business Law', 'Mg001', 'Lw019'),
    ('General', 'Constitutional Law', 'Mg001', 'Lw020');


INSERT INTO Service ([Start_Date], [End_Date], Cost, INCOME, Required_Document, Service_Name, sClientEmail, Service_ID)
VALUES
    ('2024-04-01', '2024-04-05', 100.00, 150.00, 'Document A', 'Incorporation and Business Formation', 'egtexco@example.com', 'sv001'),
    ('2024-04-05', '2024-04-10', 200.00, 300.00, 'Document B', 'Corporate Finance', 'nilett@example.com', 'sv002'),
    ('2024-04-10', '2024-04-15', 150.00, 200.00, 'Document C', 'Corporate Finance', 'sphinxelec@example.com', 'sv003'),
    ('2024-04-15', '2024-04-20', 120.00, 180.00, 'Document D', 'Corporate Governance', 'cleoconst@example.com', 'sv004'),
    ('2024-04-20', '2024-04-25', 180.00, 250.00, 'Document E', 'Mergers and Acquisitions (M&A)', 'pharpharma@example.com', 'sv005'),
    ('2024-04-25', '2024-05-01', 250.00, 400.00, 'Document F', 'Corporate Finance', 'pyrpetro@example.com', 'sv006'),
    ('2024-05-01', '2024-05-05', 300.00, 500.00, 'Document G', 'Incorporation and Business Formation', 'nefertiti@example.com', 'sv007'),
    ('2024-05-05', '2024-05-10', 180.00, 220.00, 'Document H', 'Intellectual Property Transactions', 'lotuslog@example.com', 'sv008'),
    ('2024-05-10', '2024-05-15', 200.00, 280.00, 'Document I', 'Incorporation and Business Formation', 'deltadairy@example.com', 'sv009'),
    ('2024-05-15', '2024-05-20', 150.00, 200.00, 'Document J', 'Corporate Restructuring and Reorganization', 'sakkara@example.com', 'sv010'),
    ('2024-05-20', '2024-05-25', 120.00, 180.00, 'Document K', 'Mergers and Acquisitions (M&A)', 'luxorleather@example.com', 'sv011'),
    ('2024-05-25', '2024-06-01', 100.00, 150.00, 'Document L', 'Intellectual Property Transactions', 'nassereng@example.com', 'sv012'),
    ('2024-06-01', '2024-06-05', 220.00, 350.00, 'Document M', 'Corporate Finance', 'gizaglass@example.com', 'sv013'),
    ('2024-06-05', '2024-06-10', 180.00, 250.00, 'Document N', 'Corporate Restructuring and Reorganization', 'alexagri@example.com', 'sv014'),
    ('2024-06-10', '2024-06-15', 150.00, 200.00, 'Document O', 'Mergers and Acquisitions (M&A)', 'nubianconst@example.com', 'sv015'),
    ('2024-06-15', '2024-06-20', 120.00, 180.00, 'Document P', 'Intellectual Property Transactions', 'cairoconsult@example.com', 'sv016'),
    ('2024-06-20', '2024-06-25', 180.00, 250.00, 'Document Q', 'Corporate Restructuring and Reorganization', 'nilenavco@example.com', 'sv017'),
    ('2024-06-25', '2024-07-01', 250.00, 400.00, 'Document R', 'Corporate Finance', 'memphismotors@example.com', 'sv018'),
    ('2024-07-01', '2024-07-05', 300.00, 500.00, 'Document S', 'Incorporation and Business Formation', 'upperelec@example.com', 'sv019'),
    ('2024-07-05', '2024-07-10', 180.00, 220.00, 'Document T', 'Corporate Governance', 'rosettarealestate@example.com', 'sv020');

INSERT INTO Bill (Amount, [Date], Payment_Location, Payment_Gateway, [AccountantId], bClientEmail, bServiceId, [status])
VALUES
    (1500.00, '2024-04-01', 'Head Office', 'PayPal', 'AC001', 'alexagri@example.com', 'sv001', 'approved'),
    (2000.00, '2024-04-05', 'Branch Office', 'Stripe', 'AC001', 'cairoconsult@example.com', 'sv002', 'approved'),
    (1800.00, '2024-04-10', 'Head Office', 'PayPal', 'AC001', 'cleoconst@example.com', 'sv003', 'declined'),
    (2200.00, '2024-04-15', 'Branch Office', 'Stripe', 'AC001', 'deltadairy@example.com', 'sv004', 'pending'),
    (2500.00, '2024-04-20', 'Head Office', 'PayPal', 'AC001', 'egtexco@example.com', 'sv005', 'approved'),
    (1900.00, '2024-04-25', 'Branch Office', 'Stripe', 'AC001', 'gizaglass@example.com', 'sv006', 'declined'),
    (1700.00, '2024-05-01', 'Head Office', 'PayPal', 'AC001', 'lotuslog@example.com', 'sv007', 'approved'),
    (2100.00, '2024-05-05', 'Branch Office', 'Stripe', 'AC001', 'luxorleather@example.com', 'sv008', 'pending'),
    (2400.00, '2024-05-10', 'Head Office', 'PayPal', 'AC001', 'memphismotors@example.com', 'sv009', 'approved'),
    (2600.00, '2024-05-15', 'Branch Office', 'Stripe', 'AC001', 'nassereng@example.com', 'sv010', 'declined'),
    (2300.00, '2024-05-20', 'Head Office', 'PayPal', 'AC001', 'nefertiti@example.com', 'sv011', 'approved'),
    (2700.00, '2024-05-25', 'Branch Office', 'Stripe', 'AC001', 'nilenavco@example.com', 'sv012', 'pending'),
    (2000.00, '2024-06-01', 'Head Office', 'PayPal', 'AC001', 'nilett@example.com', 'sv013', 'approved'),
    (2800.00, '2024-06-05', 'Branch Office', 'Stripe', 'AC001', 'nubianconst@example.com', 'sv014', 'declined'),
    (2200.00, '2024-06-10', 'Head Office', 'PayPal', 'AC001', 'pharpharma@example.com', 'sv015', 'pending'),
    (2900.00, '2024-06-15', 'Branch Office', 'Stripe', 'AC001', 'pyrpetro@example.com', 'sv016', 'approved'),
    (2400.00, '2024-06-20', 'Head Office', 'PayPal', 'AC001', 'rosettarealestate@example.com', 'sv017', 'declined'),
    (3000.00, '2024-06-25', 'Branch Office', 'Stripe', 'AC001', 'sakkara@example.com', 'sv018', 'pending'),
    (2500.00, '2024-07-01', 'Head Office', 'PayPal', 'AC001', 'sphinxelec@example.com', 'sv019', 'approved'),
    (3100.00, '2024-07-05', 'Branch Office', 'Stripe', 'AC001', 'upperelec@example.com', 'sv001', 'pending');

INSERT INTO SubTask ([Status], tServiceId, tManagerId, subTask_Id, subTaskName)
VALUES
    (0, 'sv001', 'Mg001', '1', 'Entity selection analysis'),
    (1, 'sv001', 'Mg001', '2', 'Drafting and filing articles of incorporation or organization'),
    (0, 'sv001', 'Mg001', '3', 'Drafting corporate bylaws or operating agreements'),
    (1, 'sv001', 'Mg001', '4', 'Advising on corporate governance structures'),
    (1, 'sv002', 'Mg001', '5', 'Drafting offering documents'),
    (0, 'sv002', 'Mg001', '6', 'Advising on securities law compliance'),
    (1, 'sv002', 'Mg001', '7', 'Negotiating financing agreements'),
    (0, 'sv002', 'Mg001', '8', 'Assisting with securities offerings'),
    (1, 'sv003', 'Mg001', '9', 'Drafting offering documents'),
    (0, 'sv003', 'Mg001', '10', 'Advising on securities law compliance'),
    (1, 'sv003', 'Mg001', '11', 'Negotiating financing agreements'),
    (0, 'sv003', 'Mg001', '12', 'Assisting with securities offerings'),
    (1, 'sv004', 'Mg001', '13', 'Reviewing and updating governance documents'),
    (0, 'sv004', 'Mg001', '14', 'Providing legal advice on governance best practices'),
    (1, 'sv004', 'Mg001', '15', 'Drafting resolutions and meeting minutes'),
    (0, 'sv004', 'Mg001', '16', 'Assisting with compliance for publicly traded companies'),
    (0, 'sv005', 'Mg001', '17', 'Due diligence investigations'),
    (1, 'sv005', 'Mg001', '18', 'Drafting and negotiating acquisition agreements'),
    (0, 'sv005', 'Mg001', '19', 'Assisting with regulatory filings'),
    (1, 'sv005', 'Mg001', '20', 'Advising on deal structuring and post-merger integration'),
    (0, 'sv006', 'Mg001', '21', 'Drafting offering documents'),
    (1, 'sv006', 'Mg001', '22', 'Advising on securities law compliance'),
    (1, 'sv006', 'Mg001', '23', 'Negotiating financing agreements'),
    (0, 'sv006', 'Mg001', '24', 'Assisting with securities offerings');


INSERT INTO PAYS (pBill_Id, pCompanyId)
VALUES
    (1, 'Lw002'),
    (2, 'Lw002'),
    (3, 'Lw003'),
    (4, 'Lw004'),
    (5, 'Lw005'),
    (6, 'Lw006'),
    (7, 'Lw007'),
    (8, 'Lw008'),
    (9, 'Lw009'),
    (10, 'Lw010'),
    (11, 'Lw011'),
    (12, 'Lw012'),
    (13, 'Lw013'),
    (14, 'Lw014'),
    (15, 'Lw015'),
    (16, 'Lw016'),
    (17, 'Lw017'),
    (18, 'Lw018'),
    (19, 'Lw019'),
    (20, 'Lw020');

INSERT INTO Works_on (wTask_Id, wCompanyId)
VALUES
    (1, 'Lw002'),
    (2, 'Lw002'),
    (3, 'Lw002'),
    (4, 'Lw002'),
    (5, 'Lw003'),
    (6, 'Lw003'),
    (7, 'Lw003'),
    (8, 'Lw003'),
    (9, 'Lw002'),
    (10, 'Lw002'),
    (11, 'Lw002'),
    (12, 'Lw002'),
    (13, 'Lw003'),
    (14, 'Lw003'),
    (15, 'Lw003'),
    (16, 'Lw003'),
    (17, 'Lw002'),
    (18, 'Lw002'),
    (19, 'Lw002'),
    (20, 'Lw002');

	select distinct s.Service_ID, c.[cEmail] 
	from SubTask as ST 
	join WORKS_ON as w on ST.subTask_Id = w.wTask_Id  
	join Service as s on s.Service_ID = st.tServiceId 
	join Client_Company as c on c.cEmail = s.sClientEmail 
	where ST.subTaskName =  'Advising on securities law compliance' and W.wCompanyId = 'Lw002' 
	
	select * from bill