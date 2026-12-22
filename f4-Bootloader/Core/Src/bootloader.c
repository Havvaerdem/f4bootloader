
#include "bootloader.h"

extern char messageBuffer[BUFFER_SIZE];
extern uint8_t bufferIndex;
extern UART_HandleTypeDef huart2;
extern uint32_t gotoAddress;
extern volatile uint8_t gotoAddressFlag;

void processBootloaderCommand(void)
{
	uint8_t command = messageBuffer[2];

	switch (command)
	{

		case GET_VERSION:
			handleGetVersion();
			break;
		case GET_HELP:
			handleGetHelp();
			break;
		case GET_ID:
			handleGetID();
			break;
		case READ_MEMORY:
			handleReadMemory();
			break;
		case GO_TO_ADDRESS:
			handleGotoAddress();
			break;
		case WRITE_MEMORY:
			handleWriteMemory();
			break;
		default:
			break;
	}

	bufferIndex = 0;
	memset(messageBuffer, 0, BUFFER_SIZE);
}


void handleGetVersion(void)
{
	uint8_t response[2] = {0};

	if (BOOTLOADER_VERSION > 0 && BOOTLOADER_VERSION <= 255)
	{
		response[0] = ACK;
		response[1] = BOOTLOADER_VERSION;
	}
	else
	{
		response[0] = NACK;
		response[1] = UNKNOWN;
	}

#ifdef PRINT_DEBUG
	printf("Bootloader Version: 0x%0x \r\n", BOOTLOADER_VERSION);
#endif
	HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);
}

void handleGetHelp(void)
{
		uint8_t commands[] = {
			GET_HELP,                    //0x00
			GET_VERSION,                 //0x01
			GET_ID,                      //0x02
			READ_MEMORY,                 //0x11
			GO_TO_ADDRESS,               //0x21
			WRITE_MEMORY,                //0x31
			ERASE,                       //0x43
			WRITE_PROTECT_UNPROTECT,     //0x63
			READOUT_PROTECT_UNPROTECT,   //0x82
			GET_CHECKSUM,                //0xA1
		};
		uint8_t totalCommands = sizeof(commands) / sizeof(commands[0]);

		uint8_t response[1 + 1 + 1 + sizeof(commands)] = {0};

		response[0] = ACK;                  // ACK
		response[1] = totalCommands;        // komut sayısı
		response[2] = BOOTLOADER_VERSION;   // sürüm
		memcpy(&response[3], commands, totalCommands);

	#ifdef PRINT_DEBUG
		printf("Help Messages:\r\n");
		for (int i = 0; i < sizeof(response); i++)
		{
			printf("%02X ", response[i]);
		}
		printf("\r\n");
	#endif
		HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);
}

void handleGetID(void)
{
	uint8_t response[4] = {0};
	uint32_t IDCode = DBGMCU->IDCODE;
	uint8_t PIDLSB = IDCode & 0xFF;

	response[0] = ACK;
	response[1] = 0x01;
	response[2] = 0x04;
	response[3] = PIDLSB;

#ifdef PRINT_DEBUG
	printf("CID Messages:\r\n");
	for (int i = 0; i < sizeof(response); i++)
	{
		printf("%02X ", response[i]);
	}
	printf("\r\n");
#endif
	HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);
}

void handleReadMemory(void)
{
	uint8_t response[1] = {0};
	uint8_t offset = 3;

	uint32_t address = ((uint8_t)messageBuffer[offset] << 24)
			| ((uint8_t)messageBuffer[offset + 1] << 16)
			| ((uint8_t)messageBuffer[offset + 2] << 8)
			| ((uint8_t)messageBuffer[offset + 3]);

	uint8_t addressCheckSum = messageBuffer[offset + 4];
	uint8_t calculatedCheckSum = messageBuffer[offset] ^ messageBuffer[offset + 1]
			^ messageBuffer[offset + 2] ^ messageBuffer[offset + 3];

	if (addressCheckSum != calculatedCheckSum)
	{
		response[0] = NACK;
		HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);
		return;
	}

	uint8_t N = messageBuffer[offset + 5];
	uint8_t NComplement = messageBuffer[offset + 6];

	if ((uint8_t)(N ^ NComplement) != 0xFF)
	{
		response[0] = NACK;
		HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);
		return;
	}

	if (!verifyAddress(address))
	{
		response[0] = NACK;
		HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);
		return;
	}

	response[0] = ACK;
	HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);

	uint8_t numberOfBytes = N + 1;
	uint8_t buffer[256];
	memcpy(buffer, (uint8_t*)address, numberOfBytes);
	HAL_UART_Transmit(UART_PORT, buffer, numberOfBytes, HAL_MAX_DELAY);
}

void handleGotoAddress(void)
{
	uint8_t response[1] = {0};
	uint8_t offset = 3;

	uint32_t address = ((uint8_t)messageBuffer[offset] << 24)
			| ((uint8_t)messageBuffer[offset + 1] << 16)
			| ((uint8_t)messageBuffer[offset + 2] << 8)
			| ((uint8_t)messageBuffer[offset + 3]);

	uint8_t addressCheckSum = messageBuffer[offset + 4];
	uint8_t calculatedCheckSum = messageBuffer[offset] ^ messageBuffer[offset + 1]
			^ messageBuffer[offset + 2] ^ messageBuffer[offset + 3];

	if (addressCheckSum != calculatedCheckSum)
	{
		response[0] = NACK;
		HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);
		return;
	}

	if (!verifyAddress(address))
	{
		response[0] = NACK;
		HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);
		return;
	}

	response[0] = ACK;
	HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);

	// Atlamayi burada (kesme icinde) degil, main'deki while(1) icinde yapiyoruz
	gotoAddress = address;
	gotoAddressFlag = 1;
}

uint8_t verifyAddress(uint32_t address)
{
	if ((address >= FLASH_BASE && address <= FLASH_END)
			|| (address >= SRAM1_BASE && address <= SRAM1_END)
			|| (address >= SRAM2_BASE && address <= SRAM2_END)
			|| (address >= BKPSRAM_BASE && address <= BKPSRAM_END))
	{
		return 1;
	}
	return 0;
}

void handleWriteMemory(void)
{
	uint8_t response[1] = {0};
	uint8_t offset = 3;

	// 1) Adres (4 bayt)
	uint32_t address = ((uint8_t)messageBuffer[offset] << 24)
			| ((uint8_t)messageBuffer[offset + 1] << 16)
			| ((uint8_t)messageBuffer[offset + 2] << 8)
			| ((uint8_t)messageBuffer[offset + 3]);

	// 2) Adres checksum
	uint8_t addressCheckSum = messageBuffer[offset + 4];
	uint8_t calculatedCheckSum = messageBuffer[offset] ^ messageBuffer[offset + 1]
			^ messageBuffer[offset + 2] ^ messageBuffer[offset + 3];

	if (addressCheckSum != calculatedCheckSum)
	{
		response[0] = NACK;
		HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);
		return;
	}

	if (!verifyAddress(address))
	{
		response[0] = NACK;
		HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);
		return;
	}

	// 3) Toplam dosya uzunlugu (4 bayt)
	uint32_t totalLength = ((uint8_t)messageBuffer[offset + 5] << 24)
			| ((uint8_t)messageBuffer[offset + 6] << 16)
			| ((uint8_t)messageBuffer[offset + 7] << 8)
			| ((uint8_t)messageBuffer[offset + 8]);

	bufferIndex = 0;
	memset(messageBuffer, 0, BUFFER_SIZE);

	// 4) Dosya parca parca geliyor: [N] [N+1 bayt veri] [checksum]
	uint32_t offsetData = 0;

	while (offsetData < totalLength)
	{
		uint8_t N;

		if (HAL_UART_Receive(UART_PORT, &N, 1, HAL_MAX_DELAY) != HAL_OK)
		{
			response[0] = NACK;
			HAL_UART_Transmit(UART_PORT, response, 1, HAL_MAX_DELAY);
			return;
		}

		uint32_t dataLength = N + 1;
		uint8_t buffer[256 + 1]; // veri + checksum

		if (HAL_UART_Receive(UART_PORT, buffer, dataLength + 1, HAL_MAX_DELAY) != HAL_OK)
		{
			response[0] = NACK;
			HAL_UART_Transmit(UART_PORT, response, 1, HAL_MAX_DELAY);
			return;
		}

		uint8_t calculatedChecksum = N;
		for (uint32_t i = 0; i < dataLength; i++)
		{
			calculatedChecksum ^= buffer[i];
		}

		uint8_t receivedChecksum = buffer[dataLength];
		if (receivedChecksum != calculatedChecksum)
		{
			response[0] = NACK;
			HAL_UART_Transmit(UART_PORT, response, 1, HAL_MAX_DELAY);
			return;
		}

		// 5) Gelen parcayi flash'a yaz
		if (flashWrite(address, buffer, dataLength) == HAL_OK)
		{
			address += dataLength;
			offsetData += dataLength;
			if (offsetData == dataLength) // ilk parca yazilinca ACK gonder
			{
				response[0] = ACK;
				HAL_UART_Transmit(UART_PORT, response, 1, HAL_MAX_DELAY);
			}
		}
		else
		{
			response[0] = NACK;
			HAL_UART_Transmit(UART_PORT, response, 1, HAL_MAX_DELAY);
			return;
		}
	}
}

HAL_StatusTypeDef flashWrite(uint32_t address, uint8_t *data, uint32_t dataLength)
{
	HAL_FLASH_Unlock();
	for (uint32_t i = 0; i < dataLength; i++)
	{
		if (HAL_FLASH_Program(FLASH_TYPEPROGRAM_BYTE, address + i, data[i]) != HAL_OK)
		{
			HAL_FLASH_Lock();
			return HAL_ERROR;
		}
	}
	HAL_FLASH_Lock();

	return HAL_OK;
}
