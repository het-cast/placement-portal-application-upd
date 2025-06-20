CREATE TABLE roles (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL
);

CREATE TABLE states (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL
);

CREATE TABLE cities (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) UNIQUE NOT NULL,
    state_id INT NOT NULL ,
	
	FOREIGN KEY (state_id) REFERENCES states(id)
);

CREATE TABLE user_accounts (
    id SERIAL PRIMARY KEY,
    email VARCHAR(255) NOT NULL,
    password VARCHAR(255) NOT NULL,
    role_id INT NOT NULL ,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,

	FOREIGN KEY (role_id) REFERENCES roles(id)
);

CREATE TABLE boards (
    id SERIAL PRIMARY KEY,
    title VARCHAR(100) NOT NULL,
    is_deleted BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE departments (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) UNIQUE NOT NULL,
    is_deleted BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE user_details (
    id SERIAL PRIMARY KEY,
    user_id INT NOT NULL ,
    first_name VARCHAR(50) NOT NULL,
    middle_name VARCHAR(50),
    last_name VARCHAR(50) NOT NULL,
    department_id INT NOT NULL ,
    designation INT,
    phone BIGINT NOT NULL,
    photo VARCHAR(255),
    gender VARCHAR(30) NOT NULL,
    address VARCHAR(255),
    state_id INT NOT NULL ,
    city_id INT NOT NULL ,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT NOW(),
    modified_at TIMESTAMP WITHOUT TIME ZONE,

	FOREIGN KEY (user_id) REFERENCES user_accounts(id),
	FOREIGN KEY (department_id) REFERENCES departments(id),
	FOREIGN KEY (state_id) REFERENCES states(id),
	FOREIGN KEY (city_id) REFERENCES cities(id)
);

CREATE TABLE student_details (
    id SERIAL PRIMARY KEY,
    student_id INT NOT NULL,
    SSC_percentage NUMERIC(5,2) NOT NULL,
    SSC_board INT NOT NULL ,
    SSC_passing_year INT NOT NULL,
    HSC_percentage NUMERIC(5,2) NOT NULL,
    HSC_board INT NOT NULL ,
    HSC_passing_year SMALLINT NOT NULL,
    cpi_diploma NUMERIC(4,2),
    enrollment_year INT,
    birthdate DATE NOT NULL,
    branch INT NOT NULL ,
    interested_for_placements BOOLEAN NOT NULL DEFAULT TRUE,
    placed_already BOOLEAN NOT NULL DEFAULT FALSE,
    backlog_atkt BOOLEAN,
    pending_backlog INT,
    CGPA NUMERIC(4,2),
    CPI NUMERIC(4,2),
    created_at TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT NOW(),
    modified_at TIMESTAMP WITHOUT TIME ZONE,
    sem_spi NUMERIC(4,2),

	FOREIGN KEY (student_id) REFERENCES user_accounts(id),
	FOREIGN KEY (SSC_board) REFERENCES boards(id),
	FOREIGN KEY (HSC_board) REFERENCES boards(id),
	FOREIGN KEY (branch) REFERENCES departments(id)
);

CREATE TABLE company_profiles (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    company_type VARCHAR(100),
    company_website VARCHAR(255),
    description TEXT,
    location TEXT,
    is_deleted BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT NOW(),
    modified_at TIMESTAMP WITHOUT TIME ZONE
);

CREATE TABLE job_titles (
    id SERIAL PRIMARY KEY,
    title VARCHAR(100) NOT NULL,
    is_deleted BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT NOW(),
    modified_at TIMESTAMP WITHOUT TIME ZONE
);

CREATE TABLE company_job_listings (
    id SERIAL PRIMARY KEY,
    company_id INT NOT NULL ,
    position_id INT NOT NULL ,
    application_start_date DATE NOT NULL,
    application_end_date DATE NOT NULL,
    min_cgpa_required NUMERIC(4,2),
    max_backlogs_allowed INT,
    minimum_salary NUMERIC(10,2),
    maximum_salary NUMERIC(10,2),
    salary_unit VARCHAR(50),
    created_at TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT NOW(),
    modified_at TIMESTAMP WITHOUT TIME ZONE,
    created_by INT NOT NULL ,
    modified_by INT,

	FOREIGN KEY (company_id) REFERENCES company_profiles(id),
	FOREIGN KEY (position_id) REFERENCES job_titles(id),
	FOREIGN KEY (created_by) REFERENCES user_accounts(id),
	FOREIGN KEY (modified_by) REFERENCES user_accounts(id)
);

CREATE TABLE application_statuses (
    id SERIAL PRIMARY KEY,
    status_title VARCHAR(100) NOT NULL
);

CREATE TABLE job_applications (
    id SERIAL PRIMARY KEY,
    student_id INT NOT NULL ,
    applied_date TIMESTAMP NOT NULL,
    modified_date TIMESTAMP NOT NULL,
    company_listing_id INT NOT NULL,
    apply_status INT NOT NULL ,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    created_at TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT NOW(),
    modified_at TIMESTAMP  WITHOUT TIME ZONE,
    created_by INT NOT NULL ,
    modified_by INT,

	FOREIGN KEY (student_id) REFERENCES user_accounts(id),
	FOREIGN KEY (company_listing_id) REFERENCES company_job_listings(id),
	FOREIGN KEY (apply_status) REFERENCES application_statuses(id),
	FOREIGN KEY (created_by) REFERENCES user_accounts(id),
	FOREIGN KEY (modified_by) REFERENCES user_accounts(id)
);

CREATE TABLE placed_students (
    id SERIAL PRIMARY KEY,
    student_id INT NOT NULL ,
    company_id INT NOT NULL ,
    placed_date DATE,
    joining_date DATE,
    created_at TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT NOW(),
    modified_at TIMESTAMP WITHOUT TIME ZONE,

	FOREIGN KEY (student_id) REFERENCES user_accounts(id),
	FOREIGN KEY (company_id) REFERENCES company_job_listings(id)
);

CREATE TABLE resumes (
    id SERIAL PRIMARY KEY,
    student_id INT NOT NULL ,
    resume_name VARCHAR(100) NOT NULL,
    resume_file_url VARCHAR(500) NOT NULL,
    created_at TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT NOW(),
    modified_at TIMESTAMP WITHOUT TIME ZONE,

	FOREIGN KEY (student_id) REFERENCES user_accounts(id)
);

ALTER TABLE departments
ALTER COLUMN "name" TYPE VARCHAR(100);

ALTER TABLE public.company_job_listings
ADD COLUMN is_deleted BOOL DEFAULT FALSE;

ALTER TABLE public.company_job_listings
ADD COLUMN generated_key VARCHAR(100);

SELECT * FROM public.company_job_listings
ORDER BY id ASC

-- Now add generated keys for the already existing ones
-- The generated keys will be like lowercase letters of both job-profiles and domain

-- I have made db more normalized and because of that changed this
CREATE TABLE company_visits (
    id SERIAL PRIMARY KEY,
    company_id INT NOT NULL,
    application_start_date DATE NOT NULL,
    application_end_date DATE NOT NULL,
    min_cgpa_required NUMERIC(4,2),
    max_backlogs_allowed INT,
    created_at TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT NOW(),
    modified_at TIMESTAMP WITHOUT TIME ZONE,
    FOREIGN KEY (company_id) REFERENCES company_profiles(id)
);

CREATE TABLE company_job_listings (
    id SERIAL PRIMARY KEY,
    company_visit_id INT NOT NULL,
    position_id INT NOT NULL,
    minimum_salary NUMERIC(10,2),
    maximum_salary NUMERIC(10,2),
    salary_unit VARCHAR(50),
    created_at TIMESTAMP NOT NULL DEFAULT NOW(),
    modified_at TIMESTAMP,
    created_by INT NOT NULL,
    modified_by INT,

    FOREIGN KEY (company_visit_id) REFERENCES company_visits(id),
    FOREIGN KEY (position_id) REFERENCES job_titles(id),
    FOREIGN KEY (created_by) REFERENCES user_accounts(id),
    FOREIGN KEY (modified_by) REFERENCES user_accounts(id)
);

UPDATE company_job_listings
SET company_visit_id = 1
WHERE company_id = 1

UPDATE company_job_listings
SET company_visit_id = 3
WHERE company_id = 2

UPDATE company_job_listings
SET company_visit_id = 3
WHERE company_id = 2