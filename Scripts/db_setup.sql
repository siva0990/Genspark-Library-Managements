CREATE TABLE "Categories" (
  "Id" SERIAL PRIMARY KEY,
  "Name" TEXT NOT NULL
);

CREATE TABLE "Books" (
  "Id" SERIAL PRIMARY KEY,
  "Title" TEXT NOT NULL,
  "Author" TEXT NOT NULL,
  "CategoryId" INTEGER REFERENCES "Categories"("Id") ON DELETE CASCADE
);

CREATE TABLE "BookCopies" (
  "Id" SERIAL PRIMARY KEY,
  "BookId" INTEGER REFERENCES "Books"("Id") ON DELETE CASCADE,
  "Barcode" TEXT UNIQUE NOT NULL,
  "Status" INTEGER NOT NULL
);

CREATE TABLE "Members" (
  "Id" SERIAL PRIMARY KEY,
  "FullName" TEXT NOT NULL,
  "Username" TEXT UNIQUE NOT NULL,
  "Password" TEXT NOT NULL,
  "PhoneNumber" TEXT UNIQUE NOT NULL,
  "Email" TEXT UNIQUE NOT NULL,
  "MembershipType" INTEGER NOT NULL,
  "Status" INTEGER NOT NULL,
  "Role" INTEGER NOT NULL,
  "JoinedDate" TIMESTAMP NOT NULL
);

CREATE TABLE "Borrowings" (
  "Id" SERIAL PRIMARY KEY,
  "MemberId" INTEGER REFERENCES "Members"("Id") ON DELETE CASCADE,
  "BookCopyId" INTEGER REFERENCES "BookCopies"("Id") ON DELETE CASCADE,
  "BorrowDate" TIMESTAMP NOT NULL,
  "DueDate" TIMESTAMP NOT NULL,
  "ReturnDate" TIMESTAMP,
  "Status" INTEGER NOT NULL
);

CREATE TABLE "Fines" (
  "Id" SERIAL PRIMARY KEY,
  "BorrowingId" INTEGER UNIQUE REFERENCES "Borrowings"("Id") ON DELETE CASCADE,
  "MemberId" INTEGER REFERENCES "Members"("Id") ON DELETE CASCADE,
  "Amount" NUMERIC NOT NULL,
  "IsPaid" BOOLEAN NOT NULL,
  "CreatedDate" TIMESTAMP NOT NULL
);

INSERT INTO "Categories" ("Id", "Name") VALUES
(1, 'Fiction'),
(2, 'Science'),
(3, 'History'),
(4, 'Biography')
ON CONFLICT ("Id") DO NOTHING;

INSERT INTO "Members" ("Id", "FullName", "Username", "Password", "PhoneNumber", "Email", "MembershipType", "Status", "Role", "JoinedDate") VALUES
(999, 'System Administrator', 'admin', '8b3ce0c3977ee6e8d53efeb1fb5b4f82bfb85e44b706c4eded197bd78875da67', '0000000000', 'admin@library.com', 2, 0, 0, '2024-01-01 00:00:00')
ON CONFLICT ("Id") DO NOTHING;

CREATE OR REPLACE FUNCTION get_member_total_fine(m_id INT)
RETURNS DECIMAL AS $$
BEGIN
    RETURN (
        SELECT COALESCE(SUM("Amount"), 0) 
        FROM "Fines" 
        WHERE "MemberId" = m_id AND "IsPaid" = false
    );
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION get_member_borrowing_summary(m_id INT)
RETURNS TABLE (
    active_count INT,
    returned_count INT,
    total_fine DECIMAL
) AS $$
BEGIN
    RETURN QUERY
    SELECT 
        (SELECT COUNT(*)::INT FROM "Borrowings" WHERE "MemberId" = m_id AND "Status" = 0),
        (SELECT COUNT(*)::INT FROM "Borrowings" WHERE "MemberId" = m_id AND "Status" = 1),
        (SELECT get_member_total_fine(m_id));
END;
$$ LANGUAGE plpgsql;
