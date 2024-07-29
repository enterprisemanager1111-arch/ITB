
declare @rxTaxClassId int = (select top 1 TaxClassID from TaxClass where Name = 'RX')
declare @rxTaxRate money = 5.50


insert into StateTaxRate(StateID, TaxClassID, TaxRate)
values 
(1, @rxTaxClassId, @rxTaxRate),--AL
(7, @rxTaxClassId, @rxTaxRate),--AZ
(8, @rxTaxClassId, @rxTaxRate),--AR
(11, @rxTaxClassId, @rxTaxRate),--CT
(13, @rxTaxClassId, @rxTaxRate),--DC
(15, @rxTaxClassId, @rxTaxRate),--FL
(16, @rxTaxClassId, @rxTaxRate),--GA
(18, @rxTaxClassId, @rxTaxRate),--HI
(19, @rxTaxClassId, @rxTaxRate),--ID
(20, @rxTaxClassId, @rxTaxRate),--IL
(22, @rxTaxClassId, @rxTaxRate),--IA
(23, @rxTaxClassId, @rxTaxRate),--KS
(24, @rxTaxClassId, @rxTaxRate),--KY
(25, @rxTaxClassId, @rxTaxRate),--LA
(26, @rxTaxClassId, @rxTaxRate),--ME
(29, @rxTaxClassId, @rxTaxRate),--MA
(30, @rxTaxClassId, @rxTaxRate),--MI
(33, @rxTaxClassId, @rxTaxRate),--MO
(36, @rxTaxClassId, @rxTaxRate),--NE
(39, @rxTaxClassId, @rxTaxRate),--NJ
(41, @rxTaxClassId, @rxTaxRate),--NY
(42, @rxTaxClassId, @rxTaxRate),--NC
(44, @rxTaxClassId, @rxTaxRate),--OH
(45, @rxTaxClassId, @rxTaxRate),--OK
(48, @rxTaxClassId, @rxTaxRate),--PA
(51, @rxTaxClassId, @rxTaxRate),--SC
(52, @rxTaxClassId, @rxTaxRate),--SD
(53, @rxTaxClassId, @rxTaxRate),--TN
(55, @rxTaxClassId, @rxTaxRate),--UT
(56, @rxTaxClassId, @rxTaxRate),--VT
(58, @rxTaxClassId, @rxTaxRate),--VA
(59, @rxTaxClassId, @rxTaxRate),--WA
(60, @rxTaxClassId, @rxTaxRate),--WV
(62, @rxTaxClassId, @rxTaxRate)--WY

