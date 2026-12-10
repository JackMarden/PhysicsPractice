# Devlog

## Step 1
Made the project and the files. It just prints the title for now. Hash map is empty still.

## Step 2
Set up the hash map with 5 buckets using id % 5.
Used linked lists to handle collisions. Insert checks
for duplicate IDs before adding to the list. Tested
with 101, 106, and another 101 to check collisions
and duplicates.

## Step 3
Added Get. It hashes the id, goes to that bucket and
walks the list until it finds the id. Returns null if
it's not there. Tested with 106 (second in its list)
and 999 which doesn't exist.

## Step 4
Added the 10 physics questions with IDs 101 to 110.
Each bucket ends up with 2 so every one has a collision.
Printed them all back with Get in a loop to check.
Kept the duplicate 101 test and the 999 test.
