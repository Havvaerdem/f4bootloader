
#include "bootloader.h"

extern char messageBuffer[BUFFER_SIZE];
extern uint8_t bufferIndex;
extern UART_HandleTypeDef huart2;
extern volatile uint32_t gotoAddress;
extern volatile uint8_t gotoAddressFlag;

void processBootloaderCommand(void)
{
	uint8_t command = messageBuffer[2];
	uint8_t length = (uint8_t)messageBuffer[1];

	// CRC kontrolu: paket 7F | len | cmd + data (len bayt) | crc | 0D 0A -> toplam len + 5 bayt.
	// Boyu tutmayan ya da CRC'si yanlis paket yolda bozulmustur: komutu calistirma, NACK gonder.
	if (bufferIndex != length + 5 ||
		calculateCRC(messageBuffer, 1, length + 1) != (uint8_t)messageBuffer[length + 2])
	{
		uint8_t response[1] = {NACK};
		HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);

		bufferIndex = 0;
		memset(messageBuffer, 0, BUFFER_SIZE);
		return;
	}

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
		case ERASE:
			handleErase();
			break;
		case WRITE_PROTECT_UNPROTECT:
			handleWriteProtectUnProtect();
			break;
		case READOUT_PROTECT_UNPROTECT:
			handleReadOutProtectUnProtect();
			break;
		case RESET_DEVICE:
			handleResetOperation();
			break;
		default:
			handleUnKnownCommand();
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
			RESET_DEVICE,                //0x89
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

/*
 * ERASE paketi: 7F | len | 43 | N | sektorler... | checksum | CRC | 0D 0A
 *   N = 0xFF          -> uygulamanin tum sektorleri (2-11) silinir, checksum = 0xFF
 *   N = 0..9          -> N+1 tane sektor numarasi gelir, checksum = N ^ sektorler
 * Sektor 0 ve 1 bootloader'in kendisi oldugu icin silinmez (NACK).
 */
void handleErase(void)
{
	uint8_t response[1] = {0};
	uint8_t offset = 3;
	uint8_t N = (uint8_t)messageBuffer[offset];

	FLASH_EraseInitTypeDef eraseInit;
	uint32_t sectorError = 0;

	eraseInit.TypeErase = FLASH_TYPEERASE_SECTORS;
	eraseInit.VoltageRange = FLASH_VOLTAGE_RANGE_3;

	if (N == ERASE_ALL_APP_SECTORS)
	{
		// 1) Checksum kontrolu
		uint8_t receivedCheckSum = (uint8_t)messageBuffer[offset + 1];
		if (receivedCheckSum != (0xFF ^ 0x00))
		{
			response[0] = NACK;
			HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);
			return;
		}

		// 2) Sektor 2'den 11'e kadar hepsini sil (bootloader'a dokunma)
		eraseInit.Sector = APP_FIRST_SECTOR;
		eraseInit.NbSectors = F407_NUMBER_OF_SECTORS - APP_FIRST_SECTOR;

		HAL_FLASH_Unlock();
		HAL_StatusTypeDef status = HAL_FLASHEx_Erase(&eraseInit, &sectorError);
		HAL_FLASH_Lock();

		response[0] = (status == HAL_OK) ? ACK : NACK;
		HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);
		return;
	}

	uint8_t numberOfSectors = N + 1;

	// 1) Paket buffer'a sigiyor mu? (3 bayt baslik + N + sektorler + checksum)
	if (offset + 1 + numberOfSectors + 1 > BUFFER_SIZE)
	{
		response[0] = NACK;
		HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);
		return;
	}

	// 2) Checksum kontrolu: N ^ sektor numaralari
	uint8_t calculatedCheckSum = N;
	for (uint8_t i = 0; i < numberOfSectors; i++)
	{
		calculatedCheckSum ^= (uint8_t)messageBuffer[offset + 1 + i];
	}
	uint8_t receivedCheckSum = (uint8_t)messageBuffer[offset + 1 + numberOfSectors];

	if (calculatedCheckSum != receivedCheckSum)
	{
		response[0] = NACK;
		HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);
		return;
	}

	// 3) Sektor numaralari gecerli mi? (2-11 arasi olmali)
	for (uint8_t i = 0; i < numberOfSectors; i++)
	{
		uint8_t sectorNumber = (uint8_t)messageBuffer[offset + 1 + i];
		if (sectorNumber < APP_FIRST_SECTOR || sectorNumber >= F407_NUMBER_OF_SECTORS)
		{
			response[0] = NACK;
			HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);
			return;
		}
	}

	// 4) Sektorleri tek tek sil
	eraseInit.NbSectors = 1;
	HAL_FLASH_Unlock();
	for (uint8_t i = 0; i < numberOfSectors; i++)
	{
		eraseInit.Sector = (uint8_t)messageBuffer[offset + 1 + i];

		if (HAL_FLASHEx_Erase(&eraseInit, &sectorError) != HAL_OK)
		{
			HAL_FLASH_Lock();
			response[0] = NACK;
			HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);
			return;
		}
	}
	HAL_FLASH_Lock();

	response[0] = ACK;
	HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);
}


// WRITE PROTECT paketi verisi: [N] [sektor...]   (N = sektor sayisi - 1)
//   N = 0xFF ve sektor yok  -> tum sektorlerin korumasi kaldirilir
//   Isaretli sektorler korunur, digerlerinin korumasi kaldirilir (kurstaki gibi)
void handleWriteProtectUnProtect(void)
{
	uint8_t response[1] = {0};
	uint8_t offset = 3;
	uint8_t N = (uint8_t)messageBuffer[offset];
	uint8_t numberOfSectors = (N == 0xFF) ? 0 : N + 1;

	// Paket buffer'a sigiyor mu?
	if (offset + 1 + numberOfSectors > BUFFER_SIZE)
	{
		response[0] = NACK;
		HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);
		return;
	}

	// Korunacak sektorlerin maskesi (F407: 12 sektor -> 12 bit)
	uint16_t wrpMask = 0;
	for (uint8_t i = 0; i < numberOfSectors; i++)
	{
		uint8_t sector = (uint8_t)messageBuffer[offset + 1 + i];
		if (sector >= F407_NUMBER_OF_SECTORS)
		{
			response[0] = NACK;
			HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);
			return;
		}
		wrpMask |= (1 << sector);
	}

	FLASH_OBProgramInitTypeDef obInit = {0};
	HAL_StatusTypeDef status;

	HAL_FLASH_OB_Unlock();

	// 1) Once butun sektorlerin korumasini kaldir
	obInit.OptionType = OPTIONBYTE_WRP;
	obInit.Banks = FLASH_BANK_1;
	obInit.WRPState = OB_WRPSTATE_DISABLE;
	obInit.WRPSector = OB_WRP_SECTOR_All;
	status = HAL_FLASHEx_OBProgram(&obInit);

	// 2) Sonra sadece secilenleri koru
	if (status == HAL_OK && wrpMask != 0)
	{
		obInit.WRPState = OB_WRPSTATE_ENABLE;
		obInit.WRPSector = wrpMask;
		status = HAL_FLASHEx_OBProgram(&obInit);
	}

	// 3) Option byte'lari flash'a yaz
	if (status == HAL_OK)
	{
		status = HAL_FLASH_OB_Launch();
	}

	HAL_FLASH_OB_Lock();

	response[0] = (status == HAL_OK) ? ACK : NACK;
	HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);
}

// READOUT PROTECT paketi verisi: [seviye]   AA = Level 0, BB = Level 1, CC = Level 2
// Level 2 KALICIDIR (debug kapanir, bir daha geri alinamaz) -> bootloader reddeder.
void handleReadOutProtectUnProtect(void)
{
	uint8_t response[1] = {0};
	uint8_t offset = 3;
	uint8_t rdpCode = (uint8_t)messageBuffer[offset];
	uint8_t rdpLevel;

	if (rdpCode == 0xAA)
	{
		rdpLevel = OB_RDP_LEVEL_0;
	}
	else if (rdpCode == 0xBB)
	{
		rdpLevel = OB_RDP_LEVEL_1;
	}
	else
	{
		// 0xCC (Level 2) ve bilinmeyen kodlar: guvenlik icin reddet
		response[0] = NACK;
		HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);
		return;
	}

	FLASH_OBProgramInitTypeDef obInit = {0};

	HAL_FLASH_OB_Unlock();

	obInit.OptionType = OPTIONBYTE_RDP;   // sadece RDP degissin
	obInit.RDPLevel = rdpLevel;

	if (HAL_FLASHEx_OBProgram(&obInit) != HAL_OK)
	{
		HAL_FLASH_OB_Lock();
		response[0] = NACK;
		HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);
		return;
	}

	// ACK'i Launch'tan ONCE gonder: Level 1 -> Level 0 gecisi tum flash'i (bootloader dahil)
	// siler, Launch'tan sonra cevap verecek kod kalmayabilir.
	response[0] = ACK;
	HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);

	HAL_FLASH_OB_Launch();
	HAL_FLASH_OB_Lock();
}

// RESET: karti yazilimla resetler (RESET butonuna basmakla ayni).
// Kurstan farki: once ACK gonderiyor, boylece Flasher komutun ulastigini goruyor.
void handleResetOperation(void)
{
	uint8_t response[1] = {ACK};
	HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);

	// Son bayt UART'tan tamamen ciksin (TC = Transmission Complete)
	while (__HAL_UART_GET_FLAG(UART_PORT, UART_FLAG_TC) == 0) { }

	HAL_NVIC_SystemReset();
}

// CRC: len'den itibaren tum baytlarin XOR'u (Flasher'daki calculateCRC ile ayni)
uint8_t calculateCRC(char *data, uint16_t startIndex, uint16_t length)
{
	uint8_t crc = 0x00;
	for (uint16_t i = 0; i < length; i++)
	{
		crc ^= (uint8_t)data[startIndex + i];
	}
	return crc;
}

// Bilinmeyen komut: bootloader bu komut kodunu tanimiyor, 0x99 gonder
void handleUnKnownCommand(void)
{
	uint8_t response[1] = {UNKNOWN};
	HAL_UART_Transmit(UART_PORT, response, sizeof(response), HAL_MAX_DELAY);
}
