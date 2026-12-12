ALTER TABLE public."Routes"
    ADD COLUMN IF NOT EXISTS "IsPublic" boolean NOT NULL DEFAULT false;
