SELECT * FROM employees

ALTER TABLE employees
ADD status VARCHAR(MAX) NULL

SELECT * FROM employees WHERE delete_date IS NULL
