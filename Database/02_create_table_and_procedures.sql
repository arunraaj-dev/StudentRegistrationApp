CREATE TABLE IF NOT EXISTS students (
    student_id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    mobile VARCHAR(10) NOT NULL CHECK (mobile ~ '^[0-9]{10}$'),
    gender VARCHAR(10) NOT NULL,
    email VARCHAR(254) NOT NULL,
    address TEXT,
    date_of_birth DATE NOT NULL,
    class_name VARCHAR(50) NOT NULL,
    father_name VARCHAR(100) NOT NULL,
    mother_name VARCHAR(100) NOT NULL
);

CREATE OR REPLACE PROCEDURE update_student(
    IN p_student_id INTEGER,
    IN p_name VARCHAR(100),
    IN p_mobile VARCHAR(10),
    IN p_gender VARCHAR(10),
    IN p_email VARCHAR(254),
    IN p_address TEXT,
    IN p_date_of_birth DATE,
    IN p_class_name VARCHAR(50),
    IN p_father_name VARCHAR(100),
    IN p_mother_name VARCHAR(100)
)
LANGUAGE plpgsql
AS $$
BEGIN
    UPDATE students
    SET name = p_name,
        mobile = p_mobile,
        gender = p_gender,
        email = p_email,
        address = p_address,
        date_of_birth = p_date_of_birth,
        class_name = p_class_name,
        father_name = p_father_name,
        mother_name = p_mother_name
    WHERE student_id = p_student_id;
END;
$$;

CREATE OR REPLACE PROCEDURE delete_student(
    IN p_student_id INTEGER
)
LANGUAGE plpgsql
AS $$
BEGIN
    DELETE FROM students
    WHERE student_id = p_student_id;
END;
$$;
