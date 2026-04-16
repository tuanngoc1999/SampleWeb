.PHONY: help build run stop clean logs restart shell test

help: ## Hiển thị trợ giúp
	@echo "SampleWeb Docker Commands:"
	@echo ""
	@grep -E '^[a-zA-Z_-]+:.*?## .*$$' $(MAKEFILE_LIST) | awk 'BEGIN {FS = ":.*?## "}; {printf "\033[36m%-15s\033[0m %s\n", $$1, $$2}'

build: ## Build Docker image
	docker-compose build

up: ## Chạy container
	docker-compose up -d

down: ## Dừng và xóa containers
	docker-compose down

stop: ## Dừng containers
	docker-compose stop

start: ## Khởi động lại containers đã dừng
	docker-compose start

restart: ## Restart containers
	docker-compose restart

logs: ## Xem logs của containers
	docker-compose logs -f

shell: ## Truy cập vào container shell
	docker exec -it sampleweb-app /bin/bash

clean: ## Dừng và xóa containers, networks, images
	docker-compose down --rmi all -v

rebuild: ## Rebuild và chạy lại
	docker-compose down
	docker-compose up -d --build

ps: ## Xem trạng thái containers
	docker-compose ps

test: ## Test ứng dụng
	@echo "Testing application..."
	@curl -s http://localhost:5084 | grep -q "SampleWeb" && echo "✓ Application is running!" || echo "✗ Application is not responding"
	@echo "Testing API endpoints..."
	@curl -s http://localhost:5084/api/sample/get | grep -q "message" && echo "✓ GET API works!" || echo "✗ GET API failed"

dev: ## Chạy trong development mode
	ASPNETCORE_ENVIRONMENT=Development docker-compose up -d --build
