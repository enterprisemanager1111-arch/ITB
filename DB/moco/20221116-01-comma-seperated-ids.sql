-- IndexedSplit ensures results retain the ordering of the comma-delimited string item input
CREATE FUNCTION [dbo].[IndexedSplit](@String ntext, @Delimiter char(1))
RETURNS @Results TABLE (Idx int, Items nvarchar(4000))
AS
BEGIN
	DECLARE @STARTINDEX INT, @ENDINDEX INT, @STRINGLEN int, @LOOPSTRING NVARCHAR(4000), @IDX int
	SET @STRINGLEN = DATALENGTH(ISNULL(@STRING, N''))/2
	SET @STARTINDEX = 1
	SET @IDX = 0

	DECLARE @SLICE nvarchar(4000)
	DECLARE @SUBSTR nvarchar(4000)

	SET @SLICE  = N''

	WHILE @STARTINDEX < @STRINGLEN+1 BEGIN
		
		SET @SUBSTR = SUBSTRING(@STRING, @STARTINDEX, 1)

		IF @SUBSTR = @Delimiter BEGIN
			IF @SLICE != N''
			BEGIN
				SET @IDX = @IDX + 1
				INSERT INTO @Results(Idx, Items) VALUES(@IDX, @SLICE)
			END
			SET @SLICE = N''
		END
		ELSE
			SET @SLICE = @SLICE+@SUBSTR

		SET @STARTINDEX = @STARTINDEX + 1
	END
	IF LEN(@SLICE) > 0
	BEGIN
		SET @IDX = @IDX + 1
		INSERT INTO @Results(Idx, Items) VALUES(@IDX, @SLICE)
	END
	RETURN
END