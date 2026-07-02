INSERT INTO public.platforms(
	id, version, created, updated, deleted, name, global_id, sync_forced)
	VALUES (next('id'), 1, now, now, null, 'WEB', uuid::new, false);

INSERT INTO public.clients(
	id, version, created, updated, deleted, name, latest_id, global_id, sync_forced)
	VALUES (next('id'), 1, now, now, ?, 'SWAGGER', 1, uuid::new, false);

INSERT INTO public.client_versions(
	id, version, released, deprecation, expiration, created, updated, deleted, client_id, version_code, version_number, version_key, download_link, changes, global_id, sync_forced)
	VALUES (next('id'), 1, now, null, null, now, now, null, 1002, '_', 1, 'SWAGGER_1', '', '', uuid::new, false);

INSERT INTO public.endpoints_version_clients(
	id, version, created, updated, deleted, endpoints_version, client_version_id, global_id, sync_forced)
	VALUES (next('id'), 1, now, now, null, 1, 1003, uuid::new, ?);