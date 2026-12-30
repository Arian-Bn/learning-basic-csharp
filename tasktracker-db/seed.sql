INSERT INTO categories (name) VALUES 
    ('Work'),
    ('Study'),
    ('Personal');


INSERT INTO tasks (title, is_completed, category_id) VALUES
    ('Set up PostgreSQL database schema', TRUE, 1),
    ('Build ASP.NET Core REST API', FALSE, 1),
    ('Solve 10 LeetCode problems', FALSE, 2),
    ('Buy groceries', FALSE, NULL);