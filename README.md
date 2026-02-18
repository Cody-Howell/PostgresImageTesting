# PostgresImageTesting

This benchmarks any differences between storing images in the Postgres database, or storing paths and using the local file system to retrieve an image. 

When uploading an image, it stores it in both places, then it just returns it based on which path was called. This isn't a _true_ test as I don't have a different API and Postgres instance with the other configuration, but this felt like a logical setup. 